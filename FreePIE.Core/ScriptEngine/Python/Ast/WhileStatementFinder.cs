using IronPython.Compiler.Ast;

namespace FreePIE.Core.ScriptEngine.Python.Ast
{
    public static class WhileStatementFinder
    {
        public static bool Contains(string script)
        {
            bool hasErrors;
            var ast = PythonAstParser.Parse(script, out hasErrors);

            var finder = new Finder();
            ast.Walk(finder);

            return finder.Found;
        }

        private class Finder : PythonWalker
        {
            public bool Found { get; private set; }

            public override bool Walk(WhileStatement node)
            {
                Found = true;
                return false;
            }
        }
    }
}
