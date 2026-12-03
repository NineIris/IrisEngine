namespace IrisEngine;
using System.Runtime.CompilerServices;
using Spectre.Console;

public class Logger
{

    public static void FatalError(
        string message,
        [CallerFilePath] string filepath = "Unknown",
        [CallerLineNumber] int lineNumber = 0,
        [CallerMemberName] string memberName = "")
    {

        AnsiConsole.MarkupLine($"[Red][Bold]FATAL ERROR[/][/] | At: {filepath} On line: {lineNumber} | {message} ");

        Environment.Exit(1);

    }

    public static void Warning(
        string message,
        [CallerFilePath] string filepath = "Unknown",
        [CallerLineNumber] int lineNumber = 0,
        [CallerMemberName] string memberName = "")
    {

        AnsiConsole.MarkupLine($"[Yellow][Bold]WARNING[/][/] | At: {filepath} On line: {lineNumber} | {message} ");


    }

    public static void Log(string message)
    {

        AnsiConsole.MarkupLine($"[Grey][Bold]WARNING[/][/] | {message}");


    }


}