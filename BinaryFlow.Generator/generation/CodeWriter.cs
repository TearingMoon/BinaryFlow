using System;
using System.Text;

namespace BinaryFlow.Generator.Generation
{
    public sealed class CodeWriter
    {
        public int IndentationLevel => _indentation;

        private readonly StringBuilder _builder;
        private int _indentation;

        public CodeWriter(StringBuilder builder)
        {
            _builder = builder ?? throw new ArgumentNullException(nameof(builder));
        }

        public void WriteLine(string code = "")
        {
            if (code.Length > 0)
            {
                _builder.Append(' ', _indentation * 4);
                _builder.Append(code);
            }

            _builder.AppendLine();
        }

        public void BeginBlock(string declaration = "")
        {
            if (declaration.Length > 0)
                WriteLine(declaration);

            WriteLine("{");
            _indentation++;
        }

        public void EndBlock(string suffix = "")
        {
            if (_indentation == 0)
                throw new InvalidOperationException("No open blocks remain.");

            _indentation--;

            WriteLine("}" + suffix);
        }

        public override string ToString()
        {
            if (_indentation != 0)
            {
                throw new InvalidOperationException(
                    $"Unbalanced code blocks. {_indentation} blocks remain open."
                );
            }

            return _builder.ToString();
        }
    }
}
