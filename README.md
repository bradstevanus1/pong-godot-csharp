### Pong
This is a recreation of the game Pong made with Godot C#; it also includes sound effects.

### Export
The game can be exported as an executable format for any desktop platform. Godot C# does not currently support exporting to weblab platforms, although this feature is planned.

### Development Tools
I used Visual Studio Code to write the C# code and debug. The only non-essential files that haven't been included in this git repo are the .vscode/ files used to: (1) find the godot engine executable (2) specify the build process when building from the IDE, and (3) create launch configurations to build and debug or attach the debugger to a running Godot process. Examples of these files follow.

#### {root}/.vscode/settings.json
```
{
    "godotTools.editorPath.godot4": "e:\\Program Files\\Godot_v4.4.1-stable_mono_win64\\Godot_v4.4.1-stable_mono_win64.exe"
}
```

#### {root}/.vscode/tasks.json
```
{
    "version": "2.0.0",
    "tasks": [
        {
            "label": "build",
            "command": "dotnet",
            "type": "process",
            "args": [
                "build"
            ],
            "problemMatcher": "$msCompile"
        }
    ]
}
```

#### {root}/.vscode/launch.json
```
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": "Play",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build",
            "program": "E:/Program Files/Godot_v4.4.1-stable_mono_win64/Godot_v4.4.1-stable_mono_win64.exe",
            "args": [],
            "cwd": "${workspaceFolder}",
            "stopAtEntry": false
        },
        {
            "name": "Attach",
            "type": "coreclr",
            "request": "attach",
        },
    ]
}
```