//
// Tests for .NET bindings for tree-sitter
// Adapted from official tree-sitter web bindings tests 'parser.test.ts'
// Copyright (c) 2025 Marius Greuel
// Copyright (c) 2018-2024 Max Brunsfeld
// SPDX-License-Identifier: MIT
//

namespace TreeSitter.Tests;

[TestClass]
public class ParserTests
{
    [TestMethod]
    public void AllowsSettingTheLanguageToNull()
    {
        using var parser = new Parser();
        Assert.IsNull(parser.Language);

        parser.Language = _javaScript;
        Assert.AreEqual(_javaScript, parser.Language);

        parser.Language = null;
        Assert.IsNull(parser.Language);
    }

    [TestMethod]
    public void ReadsFromTheGivenInput()
    {
        var sourceCode = "first_second_third";
        using var parser = new Parser(_javaScript);
        using var tree = parser.Parse(sourceCode)!;
        Assert.AreEqual("(program (expression_statement (identifier)))", tree.RootNode.Expression);
    }

    [TestMethod]
    public void CanUseTheCppParser()
    {
        using var parser = new Parser(new("cpp"));
        using var tree = parser.Parse("const char *s = R\"EOF(HELLO WORLD)EOF\";")!;
        Assert.AreEqual(
            "(translation_unit (declaration " +
            "(type_qualifier) " +
            "type: (primitive_type) " +
            "declarator: (init_declarator " +
            "declarator: (pointer_declarator declarator: (identifier)) " +
            "value: (raw_string_literal delimiter: (raw_string_delimiter) (raw_string_content) (raw_string_delimiter)))))",
            tree.RootNode.Expression);
    }

    [TestMethod]
    public void CanUseThePythonParser()
    {
        using var parser = new Parser(new("Python"));
        using var tree = parser.Parse("class A:\n  def b():\n    c()")!;
        Assert.AreEqual(
            "(module (class_definition " +
            "name: (identifier) " +
            "body: (block " +
            "(function_definition " +
            "name: (identifier) " +
            "parameters: (parameters) " +
            "body: (block (call " +
            "function: (identifier) " +
            "arguments: (argument_list)))))))",
            tree.RootNode.Expression);
    }

    [TestMethod]
    public void CanUseTheRustParser()
    {
        using var parser = new Parser(new("rust"));
        using var tree = parser.Parse("const x: &'static str = r###\"hello\"###;")!;
        Assert.AreEqual(
            "(source_file (const_item " +
            "name: (identifier) " +
            "type: (reference_type (lifetime (identifier)) type: (primitive_type)) " +
            "value: (raw_string_literal (string_content))))",
            tree.RootNode.Expression);
    }

    [TestMethod]
    public void CanUseTheTypeScriptParser()
    {
        using var parser = new Parser(new("TypeScript"));
        using var tree = parser.Parse("a()\nb()\n[c]")!;
        Assert.AreEqual(
            "(program " +
            "(expression_statement (call_expression function: (identifier) arguments: (arguments))) " +
            "(expression_statement (subscript_expression " +
            "object: (call_expression " +
            "function: (identifier) " +
            "arguments: (arguments)) " +
            "index: (identifier))))",
            tree.RootNode.Expression);
    }

    [TestMethod]
    public void ParsesOnlyTheTextWithinTheIncludedRangesIfTheyAreSpecified()
    {
        var sourceCode = "<% foo() %> <% bar %>";

        var start1 = sourceCode.IndexOf("foo");
        var end1 = start1 + 5;
        var start2 = sourceCode.IndexOf("bar");
        var end2 = start2 + 3;

        using var parser = new Parser(new("JavaScript"));
        parser.IncludedRanges =
        [
            new()
            {
                StartIndex = start1,
                EndIndex = end1,
                StartPosition = new() { Row = 0, Column = start1 },
                EndPosition = new() { Row = 0, Column = end1 },
            },
            new()
            {
                StartIndex = start2,
                EndIndex = end2,
                StartPosition = new() { Row = 0, Column = start2 },
                EndPosition = new() { Row = 0, Column = end2 },
            },
        ];
        using var tree = parser.Parse(sourceCode)!;
        Assert.AreEqual(
            "(program " +
            "(expression_statement (call_expression function: (identifier) arguments: (arguments))) " +
            "(expression_statement (identifier)))",
            tree.RootNode.Expression);
    }

    readonly Language _javaScript = new("JavaScript");
}
