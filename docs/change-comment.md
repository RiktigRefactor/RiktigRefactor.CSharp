# Change Comment and Remove Comment

These refactorings are [experimental](command-line.md): they need `--experimental`.

Change Comment replaces a comment with another one, and Remove Comment deletes it; both prove that the program stays the same.
The tool makes no claim that the new text is true, or that the old comment was not needed.
See the [specification's page](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/refactorings/change-comment.md).

## Before

```csharp
static string Widest(string[] rows)
{
    // get the rows
    // and sort them

    // sort rows by length
    Array.Sort(rows, (a, b) => a.Length - b.Length);
    return rows[^1]; // last one
}
```

## After

Change Comment of the first comment to `// Ties can come in any order.`, and Remove Comment of the other two:

```csharp
static string Widest(string[] rows)
{
    // Ties can come in any order.

    Array.Sort(rows, (a, b) => a.Length - b.Length);
    return rows[^1];
}
```

## One whole comment

The range is exactly one whole comment, which is one of these:

- A block comment, `/* … */` or `/** … */`.
- All `//` comments, or all `///` comments, on consecutive lines that start in the same column, where only the first may have code before it.
  So comments after code on consecutive lines are separate.
- One line that [another tool](#comments-that-other-tools-read) or [the compiler](#comments-that-the-compiler-reads) reads, so `// NOSONAR` between two other lines makes three comments.

A range that covers less or more is refused, and the refusal shows the whole comment at its start.
To drop only some lines, use Change Comment with all of it, and give the lines that stay.

A comment can be on the line of a directive, as in `#endif // DEBUG`, but the text of `#region`, `#error` and `#warning` is not a comment.
In a file that several target frameworks or projects compile, it is enough when one of them includes the comment.

## Layout

Change Comment puts the new text where the old comment was.
Its further lines lose the indentation that they have in common, and start in the column of the comment; those of a block comment get one more space where they all start with `*`.
Line breaks become those of the file.

Remove Comment deletes what the comment leaves behind:

- A comment alone on its lines goes with those lines.
  Of the blank lines before and after it, only the larger group stays, and none at the start or the end of the file.
- A comment after code goes with the whitespace before it.
- A comment before the code of its line goes with the whitespace after it.
- A comment inside code goes with the whitespace on both sides after `(` or `[` and before `)`, `]`, `;` or `,`.
  Elsewhere it goes with the whitespace before it where there is whitespace on both sides, and alone where there is whitespace on one side only, which stays.
  One space stays where the code would otherwise be other code, as in `return/* the count */total;`.

## Why it preserves behavior

- The compiler reads the same tokens, the same syntax tree, the same directives and the same excluded code before and after, in every target framework and project that compiles the file.
- A configuration that is not loaded reads the same too.
  A block comment between `#if` and `#endif` with a line that starts with `#` is refused, as the old and as the new one: a configuration that leaves the code out would read that line as a directive.
  So is any comment in a file that has an `#if`, and a comment or string that goes on past a line such as `#else`, since another configuration can read such a line as a directive.
- The mark of a generated file stays as it is.
- What the program gets as [caller information](command-line.md), the output of the source generators and the places that interceptors name stay the same.

A program that reads its own source, or depends on [line numbers](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/limitations.md#line-numbers-change), can notice the edit.
So can one that reads the XML documentation file at run time.
Caller information is compared only in the configurations that are loaded, except in a project that may compile [files that are not loaded](#files-that-are-not-loaded).

Without its documentation comment, a public member can get the warning CS1591, and a wrong one can give others, such as CS1570.
A warning is no reason to refuse, also where the project makes it an error with `TreatWarningsAsErrors`, so such a build can fail.

## Files that are not loaded

A project can compile other files in another configuration or on another platform, or because of a target, and only those of one are loaded.
The other refactorings [refuse such a project](../refusal-codes.md), because code that they can't see could use what they change.
These two go on, because the code of the edited file stays the same for whatever compiles it:

- The symbols make no difference, by the rules for lines that start with `#`.
  These look at the lines of the file, and not at which code the loaded configuration includes.
- The language version makes no difference.
  The compiler finds the ends of comments and strings in the same way in every version, and reports what is too new as an error; so it is refused to write a line break into a string interpolation, an error before C# 11 (`conditional-source-file`).
- A mark of a generated file is refused wherever another configuration could look for it.
- So it does not matter whether the edited file itself is compiled in only some configurations, or also by another project in some.

That leaves what reads the text of the file, or names a place in it, so these are refused with `conditional-source-file`:

- The comment is inside an expression that a call could receive as text, since another file can have an overload with `[CallerArgumentExpression]`.
  That is a part of a larger expression, such as an argument, what a method is called on, or a lambda that is passed on with all of its body, but not all of a statement.
  It counts too when an `#if` can put the comment into one, and when the file tests more than 8 symbols, which are too many to try.
  With `--allow-caller-info-changes`, the refactoring goes on, with one warning `caller-info-changed`, since it can't name the calls.
- The project has a source generator besides those that come with .NET itself, which don't read comments.
  With other files, it could write other code because of the comment.
  The compiler of Razor files is one too, so a project for ASP.NET Core with such files is refused.
- The project allows interceptors in a namespace besides those of the SDK's own source generators, since a file that is not loaded could have an `[InterceptsLocation]`.
  Without such a namespace, the compiler does not accept one.
- The build files may give the compiler a source generator, a response file, a code page or features that are not loaded, or import a file that the tool can't find or read.
  In another code page, the bytes of a comment can be a line break.

What a package or the SDK adds only in another configuration is not accounted for, as in [the other refactorings](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/limitations.md#other-build-configurations).

## Comments that the compiler reads

`<auto-generated>` or `<autogenerated>`, in a comment before the first code of the file, marks the file as generated, which [turns its nullable context off](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/language#nullable).
Changing, removing or writing such a comment is refused.
In a file with an `#if`, the mark counts anywhere, since the first code can be another in another configuration.
The other comments of a generated file are refused with `generated-code`.

## Comments that other tools read

The program is the same without them, so the refactoring goes on, with the warning `tool-may-read-comment` when the old or the new comment looks like one of these.
They are found anywhere in a comment, as in `// why // NOSONAR`.
The tool does not know every such comment, so having no warning proves nothing.

| Comment | Read by | Source |
| --- | --- | --- |
| `// ReSharper disable once UnusedMember.Global` | ReSharper or Rider | [ReSharper](https://www.jetbrains.com/help/resharper/Code_Analysis__Configuring_Warnings.html) |
| `// ReSharper restore All` | ReSharper or Rider | [ReSharper](https://www.jetbrains.com/help/resharper/Code_Analysis__Configuring_Warnings.html) |
| `// noinspection UnusedMember` | ReSharper or Rider | [JetBrains IDEs](https://www.jetbrains.com/help/idea/disabling-and-enabling-inspections.html) |
| `// @formatter:off` | ReSharper or Rider | [JetBrains IDEs](https://www.jetbrains.com/help/idea/reformat-and-rearrange-code.html) |
| `//lint -e534` | a linter | [PC-lint](https://pclintplus.com/) |
| `//-V3022` | a linter | [PVS-Studio](https://pvs-studio.com/en/docs/manual/0017/) |
| `// skipcq: CS-R1008` | a linter | [DeepSource](https://deepsource.com/blog/releases-silence-issues-in-code) |
| `// <copyright file="Order.cs" company="Shop">` | a linter | [StyleCop Analyzers](https://github.com/DotNetAnalyzers/StyleCopAnalyzers/blob/master/documentation/SA1634.md) |
| `// csharpier-ignore` | a formatter | [CSharpier](https://csharpier.com/docs/Ignore) |
| `// clang-format off` | a formatter | [ClangFormat](https://clang.llvm.org/docs/ClangFormatStyleOptions.html) |
| `// NOSONAR` | a security scanner | [SonarQube](https://docs.sonarsource.com/sonarqube-server/latest/user-guide/issues/managing/) |
| `// nosemgrep` | a security scanner | [Semgrep](https://semgrep.dev/docs/ignoring-files-folders-code) |
| `// DevSkim: ignore DS137138` | a security scanner | [DevSkim](https://github.com/microsoft/DevSkim/wiki/Suppressions) |
| `// codeql[cs/weak-crypto]` | a security scanner | [CodeQL](https://github.com/github/codeql/blob/main/shared/util/codeql/util/suppression/AlertSuppression.qll) |
| `// gitleaks:allow` | a security scanner | [Gitleaks](https://github.com/gitleaks/gitleaks) |
| `// pragma: allowlist secret` | a security scanner | [detect-secrets](https://github.com/Yelp/detect-secrets) |
| `// cspell:ignore riktig` | a spelling checker | [CSpell](https://cspell.org/docs/Configuration/document-settings) |
| `// codespell:ignore` | a spelling checker | [codespell](https://github.com/codespell-project/codespell) |
| `// Stryker disable once all` | a mutation tester | [Stryker.NET](https://stryker-mutator.io/docs/stryker-net/ignore-mutations/) |
| `//ncrunch: no coverage start` | a coverage tool | [NCrunch](https://www.ncrunch.net/documentation/concepts_code-coverage-suppression) |
| `// begin-snippet: Total` | a documentation tool | [MarkdownSnippets](https://www.nuget.org/packages/MarkdownSnippets.Tool) |
| `// end-snippet` | a documentation tool | [MarkdownSnippets](https://www.nuget.org/packages/MarkdownSnippets.Tool) |
| `// <snippet_Total>` | a documentation tool | [Microsoft Learn](https://learn.microsoft.com/en-us/contribute/content/code-in-docs) |
| `// SPDX-License-Identifier: MIT` | a license scanner | [SPDX](https://spdx.dev/learn/handling-license-info/) |
| `// language=json` | an editor | [ReSharper](https://www.jetbrains.com/help/resharper/Language_Injections.html) |
| `// lang=regex` | an editor | [Roslyn](https://github.com/dotnet/roslyn/blob/main/src/Features/Core/Portable/EmbeddedLanguages/EmbeddedLanguageCommentDetector.cs) |
| `//#region Totals` | an editor | [Visual Studio Code](https://code.visualstudio.com/docs/editing/codebasics) |
| `// vim: set ts=4:` | an editor | [Vim](https://vimhelp.org/options.txt.html) |
| `// -*- mode: csharp -*-` | an editor | [Emacs](https://github.com/emacs-mirror/emacs/blob/master/doc/emacs/custom.texi) |

`TODO` and the like, which editors list, are not recognized.

## What is refused

| Code | Reason |
| --- | --- |
| `not-one-whole-comment` | The range is not exactly one whole comment. |
| `new-text-not-one-comment` | The new text is empty, or would not be one whole comment in the file: it has a line that is no comment, ends early, is a `//` comment where code follows, or joins a comment beside it. |
| `comment-unchanged` | The comment has the new text already. |
| `comment-read-by-language` | The old or the new comment marks the file as generated. |
| `preprocessor-region` | The comment is in code that every loaded configuration leaves out, or another configuration could read it as something else. |
| `code-would-change` | The compiler would read other code, a source generator would write other code because it reads the file, or the encoding of the file can't hold the new text. |
| `would-introduce-errors` | A comment on several lines is in a string interpolation, which is an error before C# 11. |
| `caller-info` | The comment is inside an argument whose text a call receives by `[CallerArgumentExpression]`, unless `--allow-caller-info-changes` is given. |
| `unsupported-construct` | A file has an `[InterceptsLocation]`, which names a place that the edit could move. |
| `generated-code` | The file is generated, or may be. |
| `conditional-source-file` | A project may compile files that are not loaded, and the comment could matter to [what reads the text of the file there](#files-that-are-not-loaded). |

## Commit message

The [suggested message](command-line.md) starts with `. c`, for a change of comments only.
It names the member or type directly below the comment, or else the innermost one around it, or else the file.

## Command

```shell
riktig-cs change-comment --workspace App.sln --file src/Rows.cs --selection-pattern "(// get the rows\n    // and sort them)" --new-text "// Ties can come in any order." --experimental
riktig-cs remove-comment --workspace App.sln --file src/Rows.cs --selection-pattern "(// last one)" --experimental
```

`--new-text -` reads the new comment from stdin, as UTF-8, since not every shell can give an argument of several lines.

See [the command line](command-line.md) for the options every command accepts.
