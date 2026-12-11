#!/usr/bin/env node
// Runs riktig-cs with a .NET SDK found on this machine; loading a workspace needs the SDK's MSBuild.
"use strict";
const { spawnSync } = require("node:child_process");
const fs = require("node:fs");
const path = require("node:path");

const packageDirectory = path.join(__dirname, "..");
const toolDll = path.join(__dirname, "tool", "RiktigRefactor.CSharp.Tool.dll");
const minimumSdkMajorVersion = 10;
const exitError = 2;

function sdkMajorVersionsOf(dotnet) {
    const result = spawnSync(dotnet, ["--list-sdks"], { encoding: "utf8" });
    if (result.status !== 0) return undefined;
    return result.stdout
        .split(/\r?\n/)
        .map((line) => /^(\d+)\./.exec(line))
        .filter((match) => match)
        .map((match) => Number(match[1]));
}

function main(argumentsForTool) {
    if (argumentsForTool[0] === "skill") {
        process.stdout.write(fs.readFileSync(path.join(packageDirectory, "RiktigRefactor.CSharp.Tool", "SKILL.md"), "utf8"));
        return 0;
    }
    const dotnet = process.env.RIKTIG_DOTNET || "dotnet";
    const sdkMajorVersions = sdkMajorVersionsOf(dotnet);
    if (!sdkMajorVersions || !sdkMajorVersions.some((major) => major >= minimumSdkMajorVersion)) {
        let found = "not found";
        if (sdkMajorVersions) found = `SDKs: ${sdkMajorVersions.join(", ") || "none"}`;
        process.stderr.write(
            `riktig-cs needs the .NET SDK ${minimumSdkMajorVersion} or later, and found none:\n` +
                `  ${dotnet}: ${found}\n` +
                "Install it from https://dotnet.microsoft.com/download, or set RIKTIG_DOTNET to the path of dotnet.\n",
        );
        return exitError;
    }
    const result = spawnSync(dotnet, [toolDll, ...argumentsForTool], { stdio: "inherit" });
    if (result.error) {
        process.stderr.write(`riktig-cs could not run ${dotnet}: ${result.error.message}\n`);
        return exitError;
    }
    if (result.status === null) return exitError;
    return result.status;
}

process.exitCode = main(process.argv.slice(2));
