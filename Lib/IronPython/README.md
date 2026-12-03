# Patched IronPython 2.7.12

`IronPython.dll` is the netcoreapp3.1 build of IronPython 2.7.12 with `ironpython-2.7.12.patch` applied. `Directory.Build.targets` copies it in place of the one in the IronPython NuGet package. The rest of IronPython still comes from NuGet.

Without the patch, defining a new-style class (`class A(object):`) fails on .NET 9 and later. .NET 9 added members with default implementations to `ICustomTypeDescriptor`, and IronPython emits a call to a `CustomTypeDescHelpers` method for every member of that interface. 2.7.12 is the last 2.7 release, so there is no fixed package.

The patch also builds against the DynamicLanguageRuntime 1.3.1 package, the version the IronPython package depends on, and fixes the old nuget.org address in the repository's NuGet.config.

To rebuild:

```
git clone --depth 1 --branch ipy-2.7.12 https://github.com/IronLanguages/ironpython2.git
cd ironpython2
git apply <FreePIE>\Lib\IronPython\ironpython-2.7.12.patch
dotnet build Src\IronPython\IronPython.csproj -c Release -f netcoreapp3.1
```

The output is `bin\Release\netcoreapp3.1\IronPython.dll`. It is signed with the repository's `Build\Key.snk`, so it keeps the identity of the NuGet build, which `IronPython.Modules` references.
