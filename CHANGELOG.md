<!--
    Copyright (C) 2026- marinusmaurice@outlook.com
-->
# Changelog

What changed in each release of this fork, newest first. The release workflow puts the section of the version being released on its GitHub release page (with the sections of any versions before it that weren't released on their own, and a link to the full list of commits), and dnSpy's update dialog shows it, so every release needs a section here.

Each section starts with a short summary, then **New Features** (new things you can do), **Enhancements** (existing things that work better) and **Bug Fixes**, with a link to the commit for each item. Technical details are in [All changes in detail](docs/CHANGES.md#all-changes-in-detail) and in [docs/MODERNIZATION_PLAN.md](docs/MODERNIZATION_PLAN.md).

## 7.40.5.0

A security update of a library in the .NET Framework build. Also has everything in 7.40.4.0 and earlier.

### Bug Fixes

- **System.Text.Json** in the .NET Framework build had two known vulnerabilities ([CVE-2026-128145](https://github.com/advisories/GHSA-jhxf-6qff-p2jg), [CVE-2026-136570](https://github.com/advisories/GHSA-mr7c-36pq-2g89)): a server sending crafted JSON can make a program use too much CPU or memory. dnSpy reads JSON when it checks for updates and searches NuGet feeds. It's updated to the fixed version (10.0.16). The .NET builds of 7.40.4.0 already have the fixed version.

## 7.40.4.0

Also has everything in 7.40.3.0 and earlier.

### Bug Fixes

- **Start (F5) with an assembly in a single-file app selected** opened an empty Debug Program dialog. It now starts the app's exe.

## 7.40.3.0

Debugging single-file apps. Also has everything in 7.40.2.0 and earlier.

### Bug Fixes

- **Self-contained single-file apps** can be debugged now. Starting one failed with "Could not create a ICorDebug: hr=0x80131C3C", because the app doesn't include the debugger files (`mscordbi.dll`, `mscordaccore.dll`) of its .NET version. dnSpy now looks for them in the installed .NET runtimes and the NuGet package cache. If they aren't there, it downloads them from Microsoft's symbol server and keeps them in its data folder. Only files signed by Microsoft are used.
- **Breakpoints in a single-file app's assemblies** that were set before the app was started, or in the opened exe, were never hit. They work now, and are kept when you close dnSpy. When the app stops, dnSpy shows the code in the opened exe instead of opening a second copy from memory.
- **Locals** showed "Internal debugger error" in self-contained single-file apps.

## 7.40.2.0

More fixes for single-file apps: decompiling while debugging, Break at Entry Point, and the Analyzer. Also has everything in 7.40.1.0 and earlier.

### Bug Fixes

- **C# (ILSpy 11)**: while debugging a single-file app, its code could show "An error occurred ... Value cannot be null. (Parameter 'path1')" instead of the code. It happened with modules that are only in memory, when a reference couldn't be found among the open files.
- **Break at: Entry Point** (Debug Program) was ignored for single-file apps: the program just ran. It stops in `Main` now.
- **Analyzer** (Used By, Instantiated By, ...), **Show Call Graph**, **Show Type Hierarchy**, **Show Dependency Graph** and **Derived Types** didn't look at the other assemblies in a single-file app, NuGet package or Android package, so eg. a method's callers in the app's other DLLs were missing.

## 7.40.1.0

Search finds what's in single-file apps, NuGet packages, Android packages and folders. Also has everything in 7.40.0.0 and earlier.

### Bug Fixes

- **Search** (types, members, strings, decompiled code, ...) found nothing inside a single-file app (an `.exe` with its assemblies in it), a NuGet package, an Android package (`.apk`/`.aab`) or an opened folder: it only searched the assemblies opened on their own. Eg. a field `_queueName` of a single-file app wasn't found, though it was in the decompiled code. The assemblies in them are searched now.

## 7.40.0.0

Code completion in C# Interactive. Also has everything in 7.39.0.0 and earlier.

### New Features

- **Code completion in C# Interactive** (and VB Interactive): a member list after `.` and Ctrl+Space, parameter help after `(`, and a tooltip when the mouse is over a name. It knows the script helpers (`Modules`, `SelectedMember`, ...), dnlib's types and the variables of the commands run before. Tab or Enter picks the selected item; Enter again runs the command.

### Enhancements

- Code completion (also in Edit Method / Edit Class): the list closes when a character that can't be in a name is typed and nothing is selected (eg. after `[`), so the next `.` opens a new one. Where a new name is typed (eg. after `var`), the best match is only highlighted, so typing a new name doesn't replace it.

## 7.39.0.0

See the precompiled native code of ReadyToRun assemblies, and scripts that work on the open assemblies. Also has everything in 7.38.0.0 and earlier.

### New Features

- **ReadyToRun** language (in the toolbar's language list): shows the x64 or x86 code that a ReadyToRun assembly was precompiled to, eg. the .NET framework's own assemblies. Each method's code is listed with its address and bytes, and calls and loads through import cells name what they use (the method called, a string literal, a type), as links. It also works in `dnSpy.Console -l ReadyToRun`.
- **Scripts on the open assemblies** (View → C# Interactive): `Modules`, `GetModule(name)`, `SelectedMember`, `SelectedModule`, `Decompile(member, language)` and `Refresh()`, eg. to rename every method that matches a pattern and see the result at once. See [docs/SCRIPTING.md](docs/SCRIPTING.md).

## 7.38.0.0

A project template for writing dnSpy extensions. Nothing in dnSpy itself changed. Also has everything in 7.37.0.0 and earlier.

### New Features

- **`dotnet new dnspy-extension`**: creates an extension that builds against the dnSpy you have installed, with a menu command and an Assembly Explorer context menu command to start from. `dotnet run` starts dnSpy with the extension loaded. See [docs/EXTENSIONS.md](docs/EXTENSIONS.md).

## 7.37.0.0

Save heap snapshots to compare a later debugging session, updates for a dnSpy in Program Files, and a switch for font ligatures. Also has everything in 7.36.0.0 and earlier.

### New Features

- **Save Snapshot... / Open Snapshot...** in the Heap window (**Debug → Windows → Heap**): save a snapshot's types (count, size, retained size) to a `.dnheap` file and open it in a later debugging session, eg. after a fix, to see what changed (Count +/- and Size +/-). An opened snapshot stays in **Compare with** after debugging stops. (Objects can't be matched between two processes, so the New column is only for snapshots of the same session.)
- **Use font ligatures** (**Options → Environment → Font**): fonts such as Cascadia Code and Fira Code draw `=>`, `!=` and `==` as one symbol. Untick it to see every character; the code views change at once.

### Enhancements

- **Updates for a dnSpy in a folder that needs administrator rights** (eg. Program Files): **Update Now** downloads the update as before, then Windows asks for administrator permission to copy the new files. Before, dnSpy could only open the release page. The update file's SHA-256 is checked again by the part that runs as administrator, and dnSpy starts again as a normal user.

## 7.36.0.0

A Graph window: call graphs, type hierarchies and assembly dependencies as pictures. Also has everything in 7.35.0.0 and earlier.

### New Features

- **Show Call Graph** (right-click a method in the code or the Assembly Explorer): the methods that call it on the left, what it calls on the right, with arrows. **Depth** shows the callers' callers and what the called methods call, up to 3 levels.
- **Show Type Hierarchy** (right-click a type): its base types up to `object` and its interfaces above it, the types that derive from it below. For an interface: the types that implement it.
- **Show Dependency Graph** (right-click an assembly in the Assembly Explorer): the assemblies it references on the right, the open assemblies that use it on the left.
- In the Graph window (**View → Graph**), double-click a box to go to its code, or right-click it and choose **Graph from Here** to put it in the middle (**Back** goes back). Things outside the open assemblies have dashed boxes. **Save As...** saves the graph as an SVG picture or a Graphviz `.dot` file.

## 7.35.0.0

An Undo History window: see every edit you made and go back or forward to any of them. Also has everything in 7.34.0.0 and earlier.

### New Features

- **Undo History** (**Edit → Undo History**): lists your edits (Rename, Edit Method, Decrypt Strings, Apply Rename Map, ...) with the files each one changed and when, oldest first, the current state marked. Double-click an edit (or select it and press Enter) to undo or redo everything up to it in one go; "(before the first edit)" undoes them all. Undone edits are gray until a new edit replaces them, like Edit → Redo.

## 7.34.0.0

The IL editor (Edit IL Instructions) checks the stack as you edit and draws the branches as arrows. Also has everything in 7.33.1.0 and earlier.

### New Features

- **Stack check**: the instructions list has a **Stack** column, the number of values on the stack before each instruction, and the line above the list says whether the method is valid. A row turns red when something is wrong there, and its tooltip says what: an instruction that pops more than is on the stack, two paths that reach an instruction with a different stack, a branch to an instruction that isn't in the method, code that runs past the last instruction, `ret` with the wrong number of values, a `try` block entered with values on the stack, or more values than MaxStack (with Keep Old MaxStack ticked). The check runs as you edit.
- **Check before saving**: OK with stack problems lists them and asks whether to save anyway, since the runtime would reject the method (and saving the module could fail).
- **Branch arrows**: a column left of the instructions draws an arrow from each branch (`br`, `brtrue`, `leave`, each `switch` target, ...) to its target, so loops and jumps are easy to follow.

## 7.33.1.0

A fix for the .NET Framework build. Also has everything in 7.33.0.0 and earlier.

### Bug Fixes

- **.NET Framework build: debugging didn't start** when dnSpy was started through a short (8.3) path, eg. `C:\Users\ADMINI~1\...` from a shortcut, a script or `%TEMP%`: Start showed an error ("does not have a resource identified by the URI /dnSpy.Debugger.x;...") and the debugger windows (Locals, Debug Program) couldn't open, because the debugger extension was loaded twice. Extensions are now loaded once however dnSpy is started. The .NET build wasn't affected.

## 7.33.0.0

Heap snapshots: compare the heap at two breaks to see which objects are new, and see how much memory each object and type keeps alive (retained size). Also has everything in 7.32.0.0 and earlier.

### New Features

- **Take Snapshot** in the Heap window (**Debug > Windows > Heap**): saves every object on the heap at this break, with its **retained size**: the memory that only it keeps alive, so the memory a GC would free if it were gone, eg. a `Dictionary` that holds 80 MB. The types list gets a **Retained** column (objects inside another object of the same type are counted once, so a linked list's type retains what its first node does), and the objects list shows each object's retained size, biggest first.
- **Compare with**: take a snapshot, let the program run, break and take another: the types list compares the two, with a **New** column for the number of objects that weren't there in the first one. Tick **Only new** to list just those objects of a type, then **Why Alive?** to see what keeps each one alive: the way to find what leaks. Pick any earlier snapshot (or the previous break) in **Compare with**. If a GC ran in between and moved objects, the status line says so, since moved objects then count as new.
- **Export...** also saves the retained size and the new count.

### Bug Fixes

- **Why Alive?** for .NET (not .NET Framework) programs said an object listed in the Heap window was kept alive by a `StrongHandle`: that was dnSpy's own handle to show the object. dnSpy's handles are now left out, so it shows the program's own chain of references.

## 7.32.0.0

String decryption: replace an obfuscator's string decryptor calls by the strings they return, without running the obfuscated code. Also has everything in 7.31.0.0 and earlier.

### New Features

- **Decrypt Strings...**: right-click an assembly (or File menu) to find the methods that decrypt its strings (static methods that return a string and are called with constants, like `a.b(1234)` or ConfuserEx's `Get<string>(id)`) and replace each call by its string, so the decompiled code shows `"Licence key accepted"` instead of `a.b(1234)`. The decryptors run in dnSpy's own emulator, not for real: none of the assembly's code runs, and the only .NET methods it may call are ones that compute something (strings, arrays, encodings, ciphers, hashes, collections), not files, processes or reflection. The message lists what was decrypted, what wasn't and why. One edit for Edit > Undo; File > Save Module saves the decrypted assembly.
- **Decrypt Strings with This Method**: right-click a method (also in the code view) to use only it as the decryptor.
- `dnSpy.Console --decrypt-strings -o decrypted.dll obfuscated.dll` does the same from the command line (`--decryptor 0x06000012` to pick the method).

## 7.31.0.0

Rename maps: give an obfuscated assembly's types and members real names once, and apply them again to its next version. Also has everything in 7.30.0.1 and earlier.

### New Features

- **Rename... (F2)**: select a type, method, field, property or event in the assembly explorer and press F2 (or right-click it, also in the code view) to give it a new name. For a type, `Namespace.Name` also moves it to that namespace. References in the assembly are renamed too, and Edit > Undo undoes it.
- **Export Rename Map...**: right-click a renamed assembly (or File menu) to save the names you gave its types, members and parameters to a `.dnspyrenames` file.
- **Apply Rename Map...**: apply that file to another version of the assembly, eg. the next release, where the obfuscator gave everything other names. Each type and member is found again by its code and signature (whatever its name), by its old name, or by having mostly the same members, and the message lists how each one was found and which ones couldn't be found. One edit for Edit > Undo; File > Save Module saves the renamed assembly, which still runs.
- `dnSpy.Console --rename-create names.dnspyrenames original.dll renamed.dll` and `--rename-apply names.dnspyrenames -o renamed.dll new.dll` do the same from the command line.

## 7.30.0.1

A rebuild of 7.30.0.0 with no code change: its build (and those of 7.29.2.0 and 7.29.3.0) failed on GitHub because the build machine didn't have .NET 6 and 7 to run a test on, so they never got a release page or downloads. This release has everything in 7.30.0.0, 7.29.3.0 and 7.29.2.0.

## 7.30.0.0

The HTTP Traffic window now shows the bodies of the requests your ASP.NET Core program receives, and its responses. Also has everything in 7.29.3.0 and earlier.

### New Features

- **Incoming request and response bodies**: for an ASP.NET Core program, the **Request** and **Response** tabs of an incoming request (←) now show the body the client sent and the body your program answered with, eg. the JSON posted to a controller and the JSON it returned. Like outgoing bodies they're captured as your program reads and writes them, up to 1 MB each; a request body your program didn't read is marked as partial.
- **Compressed bodies are shown decoded**: a body with `Content-Encoding: gzip`, `deflate` or `br` (eg. from ASP.NET Core's response compression) is shown as the text it contains, with a note of both sizes. **Save as HAR...** writes the decoded content too. (`br` needs the .NET build of dnSpy.)

## 7.29.3.0

The last fixes from a review of the HTTP Traffic window, and a C# decompiler fix for .NET 7+ `System.Private.CoreLib`. Also has everything in 7.29.2.0 and earlier.

### Bug Fixes

- **C# (ILSpy 11)**: types with `extern` local functions, eg. `System.Threading.Thread` and `Monitor` in .NET 7 and later (the `[LibraryImport]` stubs), showed "An error occurred ... NullReferenceException" instead of the code. You saw it eg. when the debugger stopped in `Thread.Sleep`. The bug was in one of dnSpy's own additions to the decompiler, not in ILSpy.
- **Start Capture** after attaching and **Break All**: when the program is stopped where no code can run (eg. in `Thread.Sleep`), the capture is now loaded automatically the next time it pauses (a breakpoint or a step, eg. Step Out). Before, it failed with an error.

- Memory: the HTTP Traffic window keeps up to 512 MB of bodies (the oldest requests are removed after that), dnSpy no longer keeps a second copy of every request once the window is open, and the debugged program never holds more than 64 MB of messages waiting for dnSpy.
- If the HTTP capture can't start in the program (an error in the program, or it doesn't connect to dnSpy), the window now says so. Before, nothing was shown.
- When you debug several programs at once and one of them pauses for a moment to load the capture, the others now continue too. Before, they stayed paused.
- **Save as HAR...** writes binary bodies (images, files) as base64, so they're no longer corrupted.

## 7.29.2.0

More fixes for the HTTP Traffic window. Also has everything in 7.29.1.0 and earlier.

### Bug Fixes

- **Start Capture** works again after you detach and attach to the same program. Before, it did nothing the second time.
- .NET Framework requests that fail without a response (connection refused, server not found, timeout) now complete as **Failed**, with the error in the **Exception** tab. Before, they stayed pending.
- A body the program didn't read to the end is now marked as partial (and its size gets a **+**) instead of looking complete.
- **Clear** starts the **#** numbering again at 1.

## 7.29.1.0

Two fixes for the HTTP Traffic window. Also has everything in 7.29.0.0 and earlier.

### Bug Fixes

- With **Capture HTTP traffic** on, dnSpy no longer skips your stop at the start of the program: **Break at: Entry point**, **Step Into** to start debugging, or a breakpoint on the first line of `Main` now stop there as they should (the capture is still loaded). Before, the program ran on.
- A status in **Filter** (eg. `500`) now shows new requests as their responses arrive. Before, requests that came in after the filter was typed never appeared.

## 7.29.0.0

Watch the HTTP calls of the program you debug, live in dnSpy, without Fiddler: outgoing and incoming, HTTPS included, with the bodies and the code that made them. Also has everything in 7.28.0.0 and earlier.

### New Features

- **HTTP Traffic window** (**Debug → Windows → HTTP Traffic**): tick **Capture HTTP traffic**, start debugging, and every request the program sends (`HttpClient`, `HttpWebRequest`, `WebClient`) and, for ASP.NET Core programs, every request it receives is listed as it happens: time, direction, method, status, host, path, duration, size, and the code that sent it (or the controller action that handled it). Failed requests and status 400 and up are red.
- **HTTPS too**: dnSpy sees the requests inside the program, before they're encrypted and after they're decrypted, so there's no certificate to install and no proxy to set up.
- **Request and Response tabs** with the headers and bodies (JSON is indented, binary shown as hex), a **Call Stack** tab (double-click a frame to go to it) and an **Exception** tab for requests that failed.
- **Go to Code**: double-click a request to open the line that sent it.
- **Break on HTTP**: break when a request whose URL contains some text is sent, when a response has a status from a given number (eg. 500), or when a request fails. The program stops with the request on the stack, so you can look at it in the Locals window.
- **Copy URL**, **Copy as cURL** and **Save as HAR...** (opens in Fiddler, browsers' developer tools and Postman).
- Works for .NET (Core) and .NET Framework programs. **Start Capture** loads the capture into a program you attached to (break first).
- Notes: capture is off until you tick it. When on, the program stops for a moment at its entry point while the capture is loaded. .NET Framework programs: no bodies, and the sending code is shown for `HttpWebRequest`/`WebClient` only. Incoming requests: no bodies yet.

## 7.28.0.0

Find out why an object is still alive, export the heap table, and add notes to bookmarks. Also has everything in 7.27.0.0 and earlier.

### New Features

- **Why is this object alive?** In the Heap window, select an object and click **Why Alive?** (or right-click it): the chain of references from a GC root (a local variable on a thread's stack, a static field's handle, a GC handle, the finalizer queue) to the object, with the field name or array index of each step, eg. `Stack` → `List<Customer>` → `._items` → `Customer[]` → `[0]` → `Customer`. It's the shortest such chain. If nothing references the object, it says it's garbage. Works for .NET Framework and .NET.
- **Export the heap table**: **Export...** in the Heap window saves the types as shown (filtered and sorted) as CSV: type, count, size, and the change since the previous break.
- **Bookmark notes**: the Bookmarks window has a **Note** column; right-click bookmarks and choose **Edit Note...** (for one or several). Notes are saved with the bookmarks and can be searched and sorted.

## 7.27.0.0

A Heap window to find memory leaks, Find All Instances of a type, and the Async Tasks window for .NET Framework programs. Also has everything in 7.26.0.0 and earlier.

### New Features

- **Heap window** (**Debug → Windows → Heap**): while the program is paused, every type on the heap with its number of objects and total size, and how much each changed since the previous break (Count +/- and Size +/-). Break, let the program run, break again, and sort by the change to see what grows: the classic way to find a memory leak. Click a column header to sort, type in Filter to find a type. Select a type to list its objects (up to 1000) with a summary of their fields; select an object to see all its fields; double-click a field to open the object it refers to (Back goes back).
- **Find All Instances**: while debugging, right-click a class in the code or in the assembly explorer and choose **Find All Instances** to list its live objects (and those of derived classes) in the Heap window.
- Both work for .NET Framework and .NET programs. Only fields are read: no code runs in the debugged process.

### Enhancements

- **Async Tasks** now lists the tasks of .NET Framework programs too (status and type; the async method names are still .NET Core 3.0 and later only).

### Bug Fixes

- The heap is now read with ClrMD (Microsoft's library for reading .NET processes) instead of the debugger API's heap enumeration, which stopped early in .NET Framework programs. And for .NET Framework, dnSpy no longer creates debugger references (strong handles) to heap objects: in testing that crashed the debugged program in `clr.dll`.

## 7.26.0.0

Open a member's real source code with Source Link and the symbol servers, copy from the Async Tasks window, and install dnSpy with Scoop or winget. Also has everything in 7.25.0.0 and earlier.

### New Features

- **Go to Original Source**: right-click a type or member in the assembly explorer or in the code and choose **Go to Original Source** to see the source file it was compiled from, in a tab at the member's line, with C# colors. dnSpy finds the portable PDB (embedded in the DLL, next to it, in its cache, or downloaded from the Microsoft and NuGet symbol servers) and takes the source embedded in the PDB, or downloads the file from its Source Link URL (eg. GitHub, at the exact commit). Works for .NET's own assemblies (eg. `System.Linq`) and most NuGet packages. If there's no original source, dnSpy says why and you keep the decompiled code. Downloads are cached in the local data folder (`SourceLinkCache`).
- **Copy in the Async Tasks window**: select rows and press Ctrl+C, or right-click → Copy / Copy All. Tab-separated, so it pastes into a spreadsheet.
- **Scoop and winget**: every release now has a Scoop manifest (`dnspy.json`; `scoop install https://github.com/marinusmaurice/dnSpy/releases/latest/download/dnspy.json`) and a winget manifest (`winget-manifest.zip`, for submitting to winget-pkgs). Both install the self-contained .NET build in portable mode.

### Bug Fixes

- Debugger (.NET Framework): a module object the debugger didn't know (eg. mscorlib, which is shared between AppDomains) couldn't be turned into a type, so the Async Tasks heap walk found no tasks. The Async Tasks window still can't list .NET Framework tasks (the runtime's heap walk fails with CORDBG_E_READVIRTUAL_FAILURE there); it now says the heap can't be read instead of showing 0 tasks.

## 7.25.0.0

A C# version picker in the toolbar, whole namespaces decompiled in one view, async call stacks in the Async Tasks window, exporting analyzer results, and dnSpy as the just-in-time debugger for `Debugger.Launch()`. Also has everything in 7.24.0.0 and earlier.

### New Features

- **C# version in the toolbar**: next to the language drop-down, pick the C# version C# (ILSpy 11) decompiles to (C# 1 to 14, or Latest). The open C# (ILSpy 11) tabs are decompiled again right away. It's the same setting as in View → Options → Decompiler, and the box is disabled for the other languages.
- **Decompile a whole namespace**: clicking a namespace in the assembly explorer shows all its types decompiled in one view (C# (ILSpy 11) and the old C#), instead of only a list of the type names.
- **Async call stacks**: the Async Tasks window has an **Async Call Stack** column that shows which async method waits for which, eg. `Runner.OuterAsync → Worker.ChainAsync → Worker.FetchAsync`. It follows each task's continuation (the awaiting async method, a `WhenAll` task, a `ContinueWith` task).
- **Export analyzer results**: right-click a search node in the Analyzer (Used By, Read By, Assigned By, ...) and choose **Export Results...** to save the results as CSV (search, assembly, result, member, token) or as text grouped by assembly. Reading and writing a field were already separate (Read By and Assigned By), and so were a property's getter and setter.
- **Just-in-time debugger**: **Debug → Use dnSpy as the Just-In-Time Debugger** registers dnSpy for `Debugger.Launch()` (for .NET and .NET Framework; dnSpy must run as administrator to change it; the previous debugger is put back when you turn it off). When a program then calls `Debugger.Launch()`, dnSpy asks whether to attach, attaches, and lets the program continue. Before, dnSpy accepted the JIT debugger arguments but never signaled the program, which then waited for the debugger.

## 7.24.0.0

An Async Tasks window for the debugger. Also has everything in 7.23.0.0 and earlier.

### New Features

- **Async Tasks window** (**Debug → Windows → Async Tasks**): while the program is paused, lists its tasks with their status and, for async methods, the method and the `await` it's waiting at (eg. "Worker.FetchAsync – Waiting at await #2"). Double-click (or Enter) opens the async method. Completed tasks are hidden unless **Show completed tasks** is ticked. The tasks are found by walking the program's heap and only their fields are read, so no code runs in the debugged process and it also works at an unhandled exception. The async method and its `await` are shown for .NET Core 3.0 and later; for .NET Framework the window shows the tasks' status and type. At most 5000 tasks are read. Logical call stacks (which async method awaits which) aren't shown yet.

## 7.23.0.0

Search the decompiled code, find usages per assembly, generate a PDB from the menu, and an exception helper when the debugger stops at an exception. Also has everything in 7.22.0.0 and earlier.

### New Features

- **Search the decompiled code**: the Search window's **Search For** list has **Code (decompiled)**. Each type is decompiled with the current language and every matching line is a result (the line, and the type and member it's in); double-click opens that member. Plain text uses Match Case, Match Whole Words and Match Any Word as before; `/regex/` searches with a regular expression (eg. `/throw new \w+Exception/`). Decompiling big assemblies takes time, so **Selected Files** is faster than **All Files**; the search can be stopped. At most 100 results per type.
- **Generate PDB...**: right-click an assembly or module in the assembly explorer (one or several) to write a portable PDB with its decompiled C# (ILSpy 11) code embedded as source, the same as `dnSpy.Console --pdb`. With one file, the PDB is saved next to the DLL by default, where debuggers look for it. Checked: the PDB's ID matches the DLL's debug directory entry, the decompiled sources are embedded, and the methods have line information. Not tried in Visual Studio's debugger yet.
- **Exception helper**: when the debugger stops because of an exception (unhandled, or one you break on in Exception Settings), a window shows the exception's type, message and process, its inner exceptions (type and message) and the call stack, with **Break when this exception type is thrown** and **Copy Details**. It replaces the message box dnSpy showed for unhandled exceptions. The details are read from the exception's fields, so no code runs in the debugged process. The inner exceptions' own stack traces aren't shown.

### Enhancements

- Analyzer (Used By, Instantiated By, Exposed By, ...): when the results are in more than one assembly, they're grouped under a node per assembly with the number of results ("MyApp (1.0.0.0) – 3") once the search has finished. Up to 100 results, the groups are expanded.

## 7.22.0.0

Breakpoints that wait for another breakpoint or remove themselves, PDBs of decompiled code, beta versions in the update check, and a better assembly diff. Also has everything in 7.21.1.0 and earlier.

### New Features

- Dependent breakpoints: a breakpoint's settings (Breakpoints window → Settings...) have **"Only when a breakpoint with this label was hit"**. Give another breakpoint that label (Edit Labels) and this one is only checked after that one was hit in the current debug session, eg. to stop in a method only after a certain path ran.
- **"Remove the breakpoint once it's hit"**: a one-time breakpoint or tracepoint that deletes itself after it breaks or prints its message.
- `dnSpy.Console --pdb -o <dir> file.dll` writes a portable PDB for an assembly with its decompiled C# (ILSpy 11) code embedded as source, so you can debug a third-party DLL in Visual Studio with the decompiled code. The DLL needs a debug directory entry (it was built with debug information) for Visual Studio to match the PDB. Not tried in Visual Studio's debugger yet.
- Updates: **Include beta versions** (Options → Environment → General, next to the update check) also offers pre-releases (`v7.x.y.z-beta.N`).

### Enhancements

- Assembly diff: a method that was renamed *and* changed is shown as one renamed, changed method (`// body // renamed from ...`) instead of a removed and an added one, when the two methods' code is mostly the same.
- Debug history: the first stop of a debug session has its locals too. It used to go over the time limit while dnSpy loaded things for the first time, and was recorded without values.

The new texts are in English only.

## 7.21.1.0

Export to Project creates `.resx` files for WinForms forms and other resources again. Also has everything in 7.21.0.0 and earlier.

### Bug Fixes

- Export to Project wrote each form's resources as a raw `Form1.resources` file next to `Form1.cs`, where Visual Studio's designer can't open it. dnSpy now writes `Form1.resx` and nests it under `Form1.cs` (`DependentUpon`), like a project made in Visual Studio. The "Create .resx files" option in the Export to Project dialog box (and `dnSpy.Console --no-resx`) works again. It had been switched off because the old writer deserialized the resources to write them. The new writer doesn't load or run anything from the assembly: strings, numbers and dates are written as text, type-converter values (eg. a `Color`) as their string or bytes, `BinaryFormatter` objects (eg. an `ImageListStreamer`) as the same base64 data, and the images, icons and sounds of .NET 5+ apps as separate files in a `Resources` folder that the `.resx` references, the way Visual Studio stores them. Tested by `check.ps1` (`Test/WinFormsResx`, .NET 10 and .NET Framework 4.8): all 13 kinds of resources are exported, the exported project builds, and the rebuilt app's resources export to the same `.resx`. Not tried in Visual Studio's WinForms designer.

## 7.21.0.0

Android packages of .NET 9 and later MAUI apps show their assemblies. Also has everything in 7.20.0.0, 7.19.0.0, 7.18.1.0, 7.18.0.0, 7.17.0.0, 7.16.0.0, 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### Enhancements

- Opening an `.apk`/`.aab` of a .NET 9 or later Android/MAUI app lists its assemblies. These apps keep them in an assembly store inside a native library, `lib/<abi>/libassemblies.<abi>.blob.so` (.NET 9) or `lib/<abi>/libassembly-store.so` (.NET 10), that 7.17.0.0 didn't read, so the package was empty. Store formats 2 and 3 are read, with the assembly names from the store, decompressed (LZ4) like before, one folder per ABI. Tested with a real .NET 10 MAUI app (all 276 assemblies of its two ABIs open, with the right names) and by `check.ps1` (`Test/AndroidPackageCheck`).
- If a package has an assembly store dnSpy can't read (a newer format, broken data), the package's node says so in the code view instead of being silently empty. The new text is in English only.

## 7.20.0.0

Files you use often can be pinned to the top of File → Recent Files. Also has everything in 7.19.0.0, 7.18.1.0, 7.18.0.0, 7.17.0.0, 7.16.0.0, 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- Pinned recent files: right-click an assembly in the assembly explorer → **Pin to Recent Files** (click it again to unpin; it's checked when the file is pinned). Pinned files are at the top of File → Recent Files (checked, above a separator), stay in the order you pinned them, don't move when you open them and are never pushed out by other files (up to 30 pinned files, plus the 30 most recent other files). An unpinned file becomes the most recent of the other files. The recent files list in the settings keeps its format (a new `pinned` attribute), so older dnSpy versions still read it (they show the pinned files first, unpinned). The list logic is tested by `check.ps1` (`Test/RecentFilesCheck`); the menus are not click-tested. The new text is in English only.
- "Restore last session" (the other half of this TODO item) was already there: dnSpy reopens the assemblies you had open, and the tabs when Options → General → "Restore tabs at startup" is on.

## 7.19.0.0

Edit Method/Class can check your code without changing the assembly. Also has everything in 7.18.1.0, 7.18.0.0, 7.17.0.0, 7.16.0.0, 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- Edit Method (C#/VB), Edit Class and the other code editing dialog boxes have a **Test Compile** button (also Shift+F6, and in the code editor's context menu): it compiles the code and shows the errors and warnings like Compile does, but doesn't change the assembly and keeps the dialog box open. When there are no errors, the list says so. Compile (F6) still compiles and applies the code. Builds and the decompiler checks pass; the dialog box is not click-tested. The new texts are in English only.

## 7.18.1.0

Fixes a file being left locked after dnSpy tried to read a broken package. Also has everything in 7.18.0.0, 7.17.0.0, 7.16.0.0, 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### Bug Fixes

- Open from NuGet: a `.nupkg` file in a folder package source that isn't a valid zip file was left open (locked, so it couldn't be deleted or replaced) until .NET happened to clean it up. Opening an `.apk`/`.aab` file that isn't a valid zip file had the same problem. Both now close the file straight away. Tested by `check.ps1` (`Test/NuGetFeedCheck` now fails if its test folder, which holds a broken `.nupkg`, can't be deleted; this also fixes the `%TEMP%\dnspy-nugetfeedcheck-*` folder that each test run left behind).

## 7.18.0.0

dnSpy.Console can read its options from files and run many command lines in one go. Also has everything in 7.17.0.0, 7.16.0.0, 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- `dnSpy.Console --batch jobs.txt` runs each line of `jobs.txt` as its own command line, eg. one `-o C:\out\a a.dll` line per assembly to export many projects, or a `--list`/`--diff`/`--protection` line per file. Options after `--batch jobs.txt` (eg. `--no-color`, `-l`, `--asm-path`) are used for every line. Empty lines and lines starting with `#` are skipped. A line that fails doesn't stop the others; the output ends with `// batch: N command line(s), M failed` and the exit code is 1 when a line failed.
- Response files: `dnSpy.Console @options.txt` reads more options and file names from `options.txt` (several per line, double quotes around names with spaces, `#` lines are comments; response files can include other response files). Use `--` before a file name that starts with `@`.
- Tested by `check.ps1` (a response file gives the same output as the command line; a batch file with a comment, an empty line, a response file, a `--protection` line and a failing line), on the .NET and .NET Framework builds. The new help texts are in English only.

## 7.17.0.0

dnSpy opens Android packages (.apk, .aab) and shows the .NET assemblies in them, decompressed. Also has everything in 7.16.0.0, 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- Open an `.apk` or `.aab` file (File → Open has a new "Android Packages" filter, or drag and drop it): its .NET assemblies are listed by folder, like a NuGet package's. Xamarin.Android's LZ4-compressed assemblies (`XALZ`) are decompressed, and the assembly stores of .NET 6 to 8 for Android/MAUI apps (`assemblies/assemblies*.blob`, format 1) are unpacked with their names from `assemblies.manifest`; other `.dll`/`.exe` files in the package (eg. a Unity game's `assets/bin/Data/Managed`) are listed too. The package isn't kept in memory: it's read again when an assembly is opened. Not supported yet: the assembly stores of .NET 9 and later (`lib/<abi>/libassemblies.<abi>.blob.so`, format 2). Tested by `check.ps1` (`Test/AndroidPackageCheck`: test packages and LZ4 data written by the test, not packages from real apps); opening a package in the UI is not click-tested. The new filter name is in English only.

## 7.16.0.0

dnSpy shows whether an assembly looks obfuscated or packed. Also has everything in 7.15.0.0, 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- Right-click one or more assemblies in the assembly explorer → **Detect Protection**: a "Protection:" node is added at the end of the tree; select it to see, for each assembly, the signs of obfuscators and packers that `dnSpy.Console --protection` finds (marker attributes, `[SuppressIldasm]`, unreadable names, unreadable method bodies, embedded assemblies, and hints), and how many names are unreadable. The node isn't saved; remove it like any other node. Built and compiled for both .NET 10 and .NET Framework 4.8; the detection is the tested one from 7.15.0.0, the menu command and node are not click-tested.

## 7.15.0.0

dnSpy.Console can tell whether an assembly looks obfuscated or packed. Also has everything in 7.14.0.0, 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- `dnSpy.Console --protection file.dll` looks for signs of obfuscators and packers: the marker attributes that ConfuserEx, Dotfuscator, SmartAssembly, Babel, Crypto Obfuscator, Agile.NET and others leave, `[SuppressIldasm]`, many unreadable type and member names, method bodies that can't be read, and embedded assemblies (eg. Costura.Fody); `Assembly.Load(byte[])` calls, a module initializer, `[Obfuscation]` attributes and native code are listed as hints. `--protection --json` writes the same as JSON ([docs/CONSOLE_JSON.md](docs/CONSOLE_JSON.md)). These are heuristics: an obfuscator can remove its marker. Tested by `check.ps1` (a test assembly with the signs, written with dnlib, and `Test/DiffCases`, which has none); the "method bodies that can't be read" check isn't covered by a test assembly yet. No UI yet (a Protection tab is planned).

## 7.14.0.0

dnSpy.Console can list the types and members of an assembly, as text or as JSON. Also has everything in 7.13.0.0, 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- `dnSpy.Console --list file.dll` lists every type and member (fields, properties, events, methods) with its visibility, `static` and metadata token, and the number of types and members at the end; `--list --json` writes the same as JSON, with each type's base type and whether it's compiler-generated. Use it in scripts, eg. to see which public API an assembly has, or to find the token for `--md`. Several files or folders can be listed at once. The format is in [docs/CONSOLE_JSON.md](docs/CONSOLE_JSON.md). Tested by `check.ps1` (the list of `Test/DiffCases` as text and as JSON); no UI changes.

## 7.13.0.0

dnSpy.Console can write the assembly diff as JSON, for scripts and CI. Also has everything in 7.12.0.0, 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- `dnSpy.Console --diff --json OLD.dll NEW.dll` writes the differences between two versions of an assembly as JSON: a summary with counts, the added, removed, changed and renamed types and members with their metadata tokens, and the resources. With `--diff-code --json` each type also has the line diff of its decompiled code. Use it to check a new build in CI, eg. fail when a public type was removed. The format is in [docs/CONSOLE_JSON.md](docs/CONSOLE_JSON.md). Tested by `check.ps1` (the JSON of `Test/DiffCases` is parsed and compared with the text output).

## 7.12.0.0

Portable mode: keep dnSpy's settings and data in the dnSpy folder, eg. on a USB stick. Also has everything in 7.11.0.0, 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- Portable mode: put a `dnSpy.xml` file next to `dnSpy.exe` (an empty file is fine) and dnSpy keeps its settings in it, and its other data in the same folder: the startup (multicore JIT) profiles, packages downloaded by Open from NuGet, and the `Themes`, `FileLists` and C# Interactive scripts folders it also looks in. Without it, it's `%APPDATA%\dnSpy` and `%LOCALAPPDATA%\dnSpy` as before. dnSpy always looked for a `dnSpy.xml` in the folder of its own files, but in the release zips those are in the `bin` sub folder, so it only worked there; that still works, and wins when there are both. Updating keeps the file (the update copies the new files over the old ones). Tested headlessly (`Test/PortableCheck` in `check.ps1`: folder layouts with and without the file); dnSpy itself **not click-tested** in portable mode.

## 7.11.0.0

Open from NuGet uses your own package sources too: private feeds and local folders from NuGet.config. Also has everything in 7.10.0.0, 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### Enhancements

- File → Open from NuGet... searches and downloads from the package sources in your NuGet.config (`%APPDATA%\NuGet\NuGet.Config` and the machine-wide files in `%ProgramFiles(x86)%\NuGet\Config`), not only nuget.org: V3 feeds (eg. Azure Artifacts, GitHub Packages, a company feed), V2 feeds (download only, they can't be searched) and local or network folders with `.nupkg` files. The files are read the way NuGet reads them (`<clear />`, `<remove>`, disabled sources, relative paths, `%VARIABLES%`); without a NuGet.config it's nuget.org as before. A package found in more than one source is listed from the first one, and a source that fails is skipped. Feeds that need a user name and password aren't supported yet (dnSpy doesn't read `<packageSourceCredentials>`): they're skipped. Tested headlessly with fake feeds (`Test/NuGetFeedCheck` in `check.ps1`); the dialog is **not click-tested** with a real private feed.

## 7.10.0.0

Assembly diff compares the resources too and recognizes renamed types and members. Also has everything in 7.9.0.0, 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### Enhancements

- Assembly diff (Compare Assemblies, Compare with File..., `dnSpy.Console --diff`): a type, method, field, property or event that only got a new name shows as `~ ... // renamed from <old name>` instead of a removed and an added one. It counts as renamed when everything else is the same (signature, attributes, code) and it's the only candidate. The summary counts renamed types.
- Assembly diff: resources are compared by name: added, removed and changed (data, attributes, linked file or assembly), and for `.resources` files the entries that were added, removed or changed. Tested by `check.ps1` (`Test/DiffCases`).
- Patch export: renamed types and members and resource changes are listed as not included in the patch.

## 7.9.0.0

Better tracepoints: new keywords for the breakpoint messages. Also has everything in 7.8.0.0, 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### Enhancements

- Tracepoints ([docs/TRACEPOINTS.md](docs/TRACEPOINTS.md)): a breakpoint's message (Settings... → Actions) can use `$HITCOUNT` (the breakpoint's hit count, this hit included), `$TICK` (milliseconds, like Visual Studio's) and `$TIME` (the local time, `HH:mm:ss.fff`), eg. `[$TIME] #$HITCOUNT $FUNCTION x={x}`; they're in the message help too. Conditions, hit counts, process/thread filters and log-without-stopping were already there. Tested headlessly (`Test/TracepointCheck`); **not click-tested** yet.

## 7.8.0.0

Patch export/import, to keep the edits of an assembly in a file and apply them to a newer version of it. Also has everything in 7.7.0.0, 7.6.0.0 and 7.5.0.0.

### New Features

- Patch export/import ([docs/PATCH_EXPORT_IMPORT.md](docs/PATCH_EXPORT_IMPORT.md)): File → Export Patch... (also in an assembly's context menu) saves the method bodies you changed (Edit Method (C#), Edit IL Instructions) compared with the assembly's file to a `.dnspypatch` file, and lists what a patch can't hold yet (added members, attributes, resources). File → Apply Patch... applies a patch to the selected assembly, also to another version of it (methods are found by name, not by token, and array initializer data is carried along), method by method, and lists the methods it couldn't apply (not there, or a type or member they use is missing); Edit → Undo removes it, File → Save Module saves it. Patches only have method bodies for now. Tested headlessly (`Test/PatchCheck`: a patch applied to a newer version with other tokens gives the same code and output as making the edits there); the menu commands are **not click-tested** yet.
- dnSpy.Console: `--patch-create edits.dnspypatch original.dll edited.dll` and `--patch-apply edits.dnspypatch -o patched.dll new.dll`, for scripts (tested by `check.ps1`).

### Enhancements

- Assembly diff: the array initializer data types (`<PrivateImplementationDetails>/__StaticArrayInitTypeSize=12`) aren't listed as added or removed types any more.

## 7.7.0.0

A side-by-side view, to compare two languages (the new and the old C#, or C# and IL) of the same code. Also has everything in 7.6.0.0 and 7.5.0.0.

### New Features

- Side-by-side view: Window → Compare Side by Side shows the active tab's code in a second language next to it, in the next tab group (a new vertical tab group if there's only one). C# (ILSpy 11) is shown next to the old C# and the other way around, C# next to IL, VB and the other languages, IL if only one C# is there; the toolbar's language box changes the language of either side. The two tabs stay on the same node: select another type or member in one of them (in the tree view, by clicking a reference, Back/Forward) and the other one shows it too, in its own language. Run Compare Side by Side again (it's checked) to stop syncing; closing one of the tabs ends it too. Tested headlessly (`Test/SideBySideCheck`); not click-tested yet.

## 7.6.0.0

A command palette, to find and run any menu command, type or member by typing part of its name. Also has everything in 7.5.0.0.

### New Features

- Command palette: View → Command Palette... or F1 opens a list of all main menu commands that can run now (`File > Open...`, `Debug > Windows > Debug History`, ...) with their shortcuts. Type words of a command's menu path to filter it (`full screen`, initials such as `fs` or `ctvn` for Collapse Tree View Nodes, the words in any order); Up/Down select, Enter runs the command, Esc closes. Start the query with `#` to search the types and members of the loaded assemblies instead (`#list add` finds `System.Collections.Generic.List`1.Add(T)`), Enter opens the code; the best 200 matches are shown. Tested headlessly (`Test/CommandPaletteCheck`); the window isn't click-tested yet.

## 7.5.0.0

Work in progress: time-travel debugging (a history of the stops of a debugged .NET program, to look back at earlier call stacks and values), a shorter title bar and a shorter README. 7.4.1.0 was not released on its own; its changes are part of 7.5.0.0.

### New Features

- Time-travel debugging ([docs/TIME_TRAVEL_DEBUGGING.md](docs/TIME_TRAVEL_DEBUGGING.md)), in progress:
  - Recording: with Options → Debugger → Debug History → "Record debug history" on (off by default), dnSpy records each stop of a .NET process: why it stopped, the thread, the call stack and the top frame's exceptions, return values, parameters and locals (with one level of children), read without calling code in the debugged process. The newest 500 stops are kept; the limits can be changed on the same page. Not click-tested yet.
  - Debug → Windows → Debug History: a list of the recorded stops (#, time, reason, thread, method, location), and the selected stop's call stack and parameters/locals (read-only, from the recording). Double-click a frame to open its code. Status line: live or "viewing stop 12 of 40 (historical)", dropped stops.
  - Debug → Step Back / Step Forward / Return to Live (Debug History) move through the recorded stops and open the viewed stop's code; the buttons are also in the Debug History window. Continue and Step always continue the live process and return the view to the live stop. Shown when recording is on or there's a history. Not click-tested yet.
  - While an earlier stop is viewed, the code view marks its statement as historical (a "Backwards" arrow in the margin, with the call-return colors), separate from the live yellow current statement; the mark goes away when the view returns to the live stop. Step Back and Step Forward are also on the debug toolbar (after Step Out) while debugging with recording on. Shortcuts: Alt+[ (Step Back) and Alt+] (Step Forward), as in Visual Studio's IntelliTrace; shown in the Debug menu and the toolbar tooltips. Not click-tested yet.
  - Value diff: each stop is compared with the previous stop of the same method frame (same thread, method and callers, so a recursive call or another thread isn't mixed in). The Debug History window's new Changes column sums it up (`x: 1 → 2, o changed, 1 new, 1 gone`), and the selected stop's values show changed values in bold with `(was: 1)`, `(new)`, `(changed)` (a field changed) or `(gone)`. Tested headlessly (diff checks in `Test/DebugHistoryCheck`); the window isn't click-tested yet.
  - Per-variable time line: right-click a value in the Debug History window → "Show History of 'x'" shows all values `x` had at the stops of the same method and thread, oldest first (`x: 0 → 1 → 3 → 6`), with the first stop of each value and how many stops in a row kept it; the selected stop's value is bold. Double-click an entry to go to that stop. Works for fields too (`o.f`). Tested headlessly (time line checks in `Test/DebugHistoryCheck`); the window isn't click-tested yet.
  - Tests: `Test/DebugHistoryCheck` (run in CI) checks the history, Step Back/Forward, the value diff and the time line without a debugged process, and that the history stays consistent when the debugger thread records while the UI moves through it. The recorder and the UI can't be tested unattended; click-test steps are in `docs/TIME_TRAVEL_DEBUGGING.md`.

### Enhancements

- The README says why this fork exists and lists its most important changes, with a link to the original dnSpy; the details moved to [docs/CHANGES.md](docs/CHANGES.md).

### Bug Fixes

- The title bar showed the full commit hash (`dnSpy v7.3.0.0+fd14f75aa01f9b23fa9a5b04cb2fec5384522649 (64-bit, ...)`); it shows `dnSpy v7.5.0.0 (64-bit, ...)` now.

## 7.4.0.0

The C# (ILSpy 11) decompiler is updated to ILSpy 11.2's engine (ICSharpCode.Decompiler 11.2), which decompiles more code correctly. See [ILSpy 11.2's release notes](https://github.com/icsharpcode/ILSpy/releases/tag/v11.2) for everything that changed in the engine.

### Enhancements

- C# (ILSpy 11) uses ICSharpCode.Decompiler 11.2 (was 11.1). Among the engine's changes:
  - `value with { }` for records copied without changes ([ILSpy#4236](https://github.com/icsharpcode/ILSpy/pull/4236)), required members on record copy constructors ([ILSpy#4185](https://github.com/icsharpcode/ILSpy/pull/4185))
  - VB.NET closures and VB `WithEvents` WinForms code decompile better ([ILSpy#4222](https://github.com/icsharpcode/ILSpy/pull/4222), [ILSpy#4201](https://github.com/icsharpcode/ILSpy/pull/4201))
  - Extension method calls, generated closure cache types and property backing fields are recognized more often ([ILSpy#4160](https://github.com/icsharpcode/ILSpy/pull/4160), [ILSpy#4188](https://github.com/icsharpcode/ILSpy/pull/4188), [ILSpy#4171](https://github.com/icsharpcode/ILSpy/pull/4171))
  - Error comments in decompiled code say which member they're about ([ILSpy#4179](https://github.com/icsharpcode/ILSpy/pull/4179))

### Bug Fixes

- Engine fixes from ILSpy 11.2, among them: `?.` chains with `GetValueOrDefault()` ([ILSpy#4253](https://github.com/icsharpcode/ILSpy/pull/4253)), `await` on `ref` values ([ILSpy#4251](https://github.com/icsharpcode/ILSpy/pull/4251)), `foreach` with named arguments ([ILSpy#4228](https://github.com/icsharpcode/ILSpy/pull/4228)), `nint` in conditionals ([ILSpy#4232](https://github.com/icsharpcode/ILSpy/pull/4232)), `continue` through `try`/`finally` ([ILSpy#4225](https://github.com/icsharpcode/ILSpy/pull/4225)), invalid null-conditional extension calls ([ILSpy#4220](https://github.com/icsharpcode/ILSpy/pull/4220)), mixed array initializers ([ILSpy#4202](https://github.com/icsharpcode/ILSpy/pull/4202)), captured local names ([ILSpy#4200](https://github.com/icsharpcode/ILSpy/pull/4200)), UTF-8 literal spans ([ILSpy#4194](https://github.com/icsharpcode/ILSpy/pull/4194)) and exceptions on obfuscated code ([ILSpy#4288](https://github.com/icsharpcode/ILSpy/pull/4288)).
- A build of dnSpy after a decompiler package update could keep the previous version's renamed decompiler (the package's files keep their old timestamps).

## 7.3.0.0

dnSpy can now keep itself up to date: it tells you when a new version is out, shows what changed, and installs it for you. Release notes like these now come with every release.

### New Features

- Updates: dnSpy checks this fork's releases once a day, and on demand from **Help → Check for Updates...**. When a newer version is out it shows its release notes, and **Update Now** downloads the zip for your build, checks its SHA-256 hash, closes dnSpy, replaces the files and starts dnSpy again. Your settings are kept. ([fba6a87](https://github.com/marinusmaurice/dnSpy/commit/fba6a8713))
- Release notes like these on every release page and in the update dialog (from `CHANGELOG.md`).

### Enhancements

- The daily update check can be turned off in the update dialog or in **Options → Environment → General**. ([fba6a87](https://github.com/marinusmaurice/dnSpy/commit/fba6a8713))
- If dnSpy can't write to its own folder (eg. Program Files), the update dialog says so and offers the release page instead. ([fba6a87](https://github.com/marinusmaurice/dnSpy/commit/fba6a8713))

### Bug Fixes

- **Help → Latest Release** opened the original dnSpy's releases instead of this fork's. ([fba6a87](https://github.com/marinusmaurice/dnSpy/commit/fba6a8713))

## 7.2.0.0

Compare two versions of an assembly to see exactly what changed, down to the decompiled code. Opening NuGet packages got a proper search dialog.

### New Features

- Assembly diff: select two assemblies and choose **Compare Assemblies**, or right-click one and choose **Compare with File...**. A diff node lists the added, removed and changed types and members (method bodies are compared by their IL, so a rebuild of the same code shows no differences), and each type shows the line diff of its decompiled code in green and red. ([73a90e6](https://github.com/marinusmaurice/dnSpy/commit/73a90e6d8))
- `dnSpy.Console --diff old.dll new.dll` prints the same list, `--diff-code` also the code diffs. ([73a90e6](https://github.com/marinusmaurice/dnSpy/commit/73a90e6d8))

### Enhancements

- **Open from NuGet** is a search dialog: nuget.org results as you type, the package's details, a version picker and an option for prereleases. ([73a90e6](https://github.com/marinusmaurice/dnSpy/commit/73a90e6d8))

### Bug Fixes

- Building dnSpy in Visual Studio after a build of only one target framework failed with "Could not find a part of the path 'C:\lib\netstandard2.0\ICSharpCode.Decompiler.dll'"; it now says to restore the solution. ([73a90e6](https://github.com/marinusmaurice/dnSpy/commit/73a90e6d8))

## 7.1.0.0

Open the apps and packages modern .NET ships as: single-file apps and NuGet packages, straight from disk or from nuget.org.

### New Features

- Single-file apps: open a .NET single-file app (`PublishSingleFile`, .NET Core 3.x to .NET 10, also compressed and self-contained ones) and browse the assemblies inside it. ([f090047](https://github.com/marinusmaurice/dnSpy/commit/f090047b5))
- NuGet packages: open `.nupkg` files; their assemblies are grouped by folder (`lib/net8.0`, `lib/netstandard2.0`, ...). ([f090047](https://github.com/marinusmaurice/dnSpy/commit/f090047b5))
- **File → Open from NuGet...** downloads a package from nuget.org, or uses the copy in your NuGet cache, and opens it. ([f090047](https://github.com/marinusmaurice/dnSpy/commit/f090047b5))

### Enhancements

- References between the assemblies in a bundle or package resolve to its own copies (eg. a self-contained app's runtime), so Go to Definition stays in the bundle. ([f090047](https://github.com/marinusmaurice/dnSpy/commit/f090047b5))

## 7.0.7.0

A bug-fix release for Export to Project of VB WPF apps.

### Bug Fixes

- Exporting a VB WPF app as a C# project didn't build: the code-behind had stubs and `x:Name` properties that the WPF build generates again. ([c528b3b](https://github.com/marinusmaurice/dnSpy/commit/c528b3b19))
- CI uses the current GitHub Actions versions (the old ones ran on a deprecated Node.js). ([c528b3b](https://github.com/marinusmaurice/dnSpy/commit/c528b3b19))

## 7.0.6.0

The C# (ILSpy 11) settings speak your language.

### Enhancements

- The C# (ILSpy 11) settings page and its `dnSpy.Console` options are translated into the 13 languages dnSpy has. ([17ee25e](https://github.com/marinusmaurice/dnSpy/commit/17ee25e27))

### Bug Fixes

- The long "Clean up ILSpy's output" option was cut off; it wraps now. ([17ee25e](https://github.com/marinusmaurice/dnSpy/commit/17ee25e27))

## 7.0.5.0

A bug-fix release for the debugger's Watch window.

### Bug Fixes

- Watch expressions that pass a local or parameter of the current method as `out`/`ref` (`int.TryParse(s, out existingLocal)`) showed "Internal debugger error". ([245be83](https://github.com/marinusmaurice/dnSpy/commit/245be833e))

## 7.0.4.0

A bug-fix release for the debugger's Watch window.

### Bug Fixes

- Watch expressions that declare a variable (`int.TryParse(s, out var n) ? n : -1`, `dict.TryGetValue(k, out var v)`) showed "Internal debugger error". ([cf12a7e](https://github.com/marinusmaurice/dnSpy/commit/cf12a7e5c))

## 7.0.3.0

A bug-fix release for Export to Project.

### Bug Fixes

- Span collection expressions with `?:`/`??` elements inside `fixed` statements exported as code that doesn't compile. ([035ea04](https://github.com/marinusmaurice/dnSpy/commit/035ea045f))

## 7.0.2.0

A bug-fix release for Export to Project, tested on Roslyn itself.

### Bug Fixes

- Export to Project of Roslyn (Microsoft.CodeAnalysis.dll) built with 4 errors; it builds without errors now. ([fc69dc2](https://github.com/marinusmaurice/dnSpy/commit/fc69dc2bd))
- A `file` class in a file named PrivateImplementationDetails.cs decompiled to nothing. ([fc69dc2](https://github.com/marinusmaurice/dnSpy/commit/fc69dc2bd))

## 7.0.1.0

A bug-fix release for WPF apps' XAML.

### Bug Fixes

- XAML (BAML) of .NET 5+ WPF apps lost every event handler, and events in templates and style `EventSetter`s were lost on all frameworks; exported WPF projects built but did nothing. ([eff1f84](https://github.com/marinusmaurice/dnSpy/commit/eff1f845d))

### Enhancements

- dnSpy's files have the release as their file version (7.x.y.z). ([eff1f84](https://github.com/marinusmaurice/dnSpy/commit/eff1f845d))

## 7.0.0

The first release of this fork: dnSpy for .NET 10 and .NET Framework 4.8 (was .NET 5 / .NET Framework 4.8), with the current ILSpy decompiler and Roslyn. See [What's new in 7.0](docs/CHANGES.md#whats-new-in-70) for the full list.

### New Features

- New default decompiler **C# (ILSpy 11)**, based on the current ILSpy engine: choose the C# version to decompile to (C# 1 to 14), current C# features (async streams, records, switch expressions, patterns, ...), its own settings page and full debugger support. The old decompiler is still a language choice.
- Release zips built by GitHub Actions for every tag, with a decompiler regression test.

### Enhancements

- Debugs .NET Core 3.1 and .NET 5-10 apps, .NET Framework and Unity.
- Roslyn 5.9: Edit Method, C# Interactive and the debugger's expression evaluator understand C# 14.
- Export to Project: Visual Studio 2022/2026 projects, and SDK-style projects for .NET Core/.NET 5+ that build.

### Bug Fixes

- Stepping over `await` with the new decompiler ran to the end of the program. ([af366c2](https://github.com/marinusmaurice/dnSpy/commit/af366c230))
