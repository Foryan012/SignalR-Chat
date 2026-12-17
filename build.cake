var solution = "SignalR-Chat.slnx";
var webProjectDir = "./src/Chat.Client.Web";

Task("Clean")
    .Does(() =>
    {
        CleanDirectory("artifacts");
    });

Task("Restore")
    .Does(() =>
    {
        DotNetRestore(solution);
    });

Task("Build")
    .IsDependentOn("Clean")
    .IsDependentOn("Restore")
    .Does(() =>
    {
        DotNetBuild(solution, new DotNetBuildSettings
        {
            Configuration = "Release"
        });
    });

Task("Web-Clients")
    .Does(() =>
    {
        Information("Сборка web-клиента через npm/vite");

        var npmPath = System.Environment.GetEnvironmentVariable("ProgramFiles")
            + System.IO.Path.DirectorySeparatorChar + "nodejs" + System.IO.Path.DirectorySeparatorChar + "npm.cmd";
        var npmDir = System.IO.Path.GetDirectoryName(npmPath);

        var installSettings = new ProcessSettings
        {
            WorkingDirectory = webProjectDir,
            Arguments = "install"
        };
        var installExit = StartProcess(npmPath, installSettings);
        if (installExit != 0)
            throw new Exception($"npm install завершился с кодом {installExit}");

        var buildSettings = new ProcessSettings
        {
            WorkingDirectory = webProjectDir,
            Arguments = "run build"
        };
        var buildExit = StartProcess(npmPath, buildSettings);
        if (buildExit != 0)
            throw new Exception($"npm run build завершился с кодом {buildExit}");
    });

Task("Default")
    .IsDependentOn("Build")
    .IsDependentOn("Web-Clients");

RunTarget(Argument("target", "Default"));