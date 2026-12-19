# Working on WoofWare.Whippet

Keep source generation changes covered by `WoofWare.Whippet.Test`. Formatting integration has a separate suite in `WoofWare.Whippet.Fantomas.Test`.

Run these checks from the repository root.

```sh
nix develop -c dotnet build
nix develop -c dotnet test
```
