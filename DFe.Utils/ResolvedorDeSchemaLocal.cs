using System;
using System.IO;
using System.Xml;

namespace DFe.Utils
{
    public sealed class ResolvedorDeSchemaLocal : XmlUrlResolver
    {
        private readonly string _pastaDosSchemas;

        public ResolvedorDeSchemaLocal(string pastaDosSchemas)
        {
            if (string.IsNullOrWhiteSpace(pastaDosSchemas))
                throw new ArgumentException("Pasta dos schemas não informada.", nameof(pastaDosSchemas));

            _pastaDosSchemas = Path.GetFullPath(pastaDosSchemas).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        }

        public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
        {
            if (absoluteUri == null || !absoluteUri.IsFile)
                throw new XmlException("Schema fora da pasta de schemas: " + absoluteUri);

            string caminho = Path.GetFullPath(absoluteUri.LocalPath);

            if (!caminho.StartsWith(_pastaDosSchemas, StringComparison.OrdinalIgnoreCase))
                throw new XmlException("Schema fora da pasta de schemas: " + absoluteUri);

            return base.GetEntity(absoluteUri, role, ofObjectToReturn);
        }
    }
}
