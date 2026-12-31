namespace WoofWare.Whippet.Fantomas.Test

open System.Text.RegularExpressions
open Fantomas.FCS
open Fantomas.FCS.Syntax
open Fantomas.FCS.Text
open FsUnitTyped
open NUnit.Framework
open WoofWare.Whippet.Fantomas

[<TestFixture>]
module TestAstHelper =
    /// The arguments of the only method of an interface: `abstract M : {args} -> int`.
    let private parseArgs (args : string) : TupledArg list =
        let parsed, diags =
            Parse.parseFile false (SourceText.ofString $"type I<'a> =\n    abstract M : %s{args} -> int") []

        diags |> shouldBeEmpty

        let decls =
            match parsed with
            | ParsedInput.ImplFile file ->
                file.Contents
                |> List.collect (fun (SynModuleOrNamespace (decls = decls)) -> decls)
            | ParsedInput.SigFile _ -> failwith "logic error"

        match decls with
        | [ SynModuleDecl.Types ([ ty ], _) ] -> (AstHelper.parseInterface ty).Members |> List.exactlyOne |> _.Args
        | _ -> failwith $"logic error: %O{decls}"

    /// The type, without the positions in the file that `%A` prints.
    let private withoutRanges (ty : SynType) : string =
        Regex.Replace ($"%A{ty}", @"\(\d+,\d+--\d+,\d+\)", "")

    let private types : string list =
        [
            "int"
            "'a"
            "System.DateTime"
            "int[]"
            "string list"
            "list<string>"
            "(int * string)"
            "(int -> string)"
            "struct (int * string)"
            "{| A : int |}"
        ]

    let unnamedCases = List.allPairs types types |> List.map TestCaseData

    [<TestCaseSource(nameof unnamedCases)>]
    let ``Tupled arguments have the same types with and without names`` (ty1 : string, ty2 : string) =
        let types (args : string) : string list =
            match parseArgs args with
            | [ arg ] ->
                arg.HasParen |> shouldEqual false
                arg.Args |> List.map (fun arg -> withoutRanges arg.Type)
            | args -> failwith $"expected one tupled argument, got: %O{args}"

        types $"%s{ty1} * %s{ty2}" |> shouldEqual (types $"x : %s{ty1} * y : %s{ty2}")
