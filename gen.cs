using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;

class Program {
    static void Main() {
        var files = Directory.GetFiles(""src/CommunityHub.Application/Infrastructure/Database/Repositories"", ""*DbRepository.cs"");
        var outDir = ""src/CommunityHub.Application/Core/Domain/RepositoryInterfaces"";
        Directory.CreateDirectory(outDir);

        foreach (var file in files) {
            var text = File.ReadAllText(file);
            var repoName = Path.GetFileNameWithoutExtension(file);
            var interfaceName = ""I"" + repoName.Replace(""Db"", """");
            
            // basic match for methods
            // ignoring constructors
            var regex = new Regex(@""public\s+(?!"" + repoName + @"")[a-zA-Z0-9_\<\>\[\]\?]+\s+[a-zA-Z0-9_]+\s*\([^)]*\)"");
            var matches = regex.Matches(text);

            var methods = matches.Cast<Match>()
                .Select(m => m.Value.Replace(""public "", """").Trim() + "";"")
                .Where(m => !m.Contains(""/*"") && !m.Contains("" //""))
                .ToList();

            var interfaceCode = $@""using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{{
    public interface {interfaceName}
    {{
        {string.Join(""\n        "", methods)}
    }}
}}
"";
            File.WriteAllText(Path.Combine(outDir, interfaceName + "".cs""), interfaceCode);
            Console.WriteLine($""Generated {interfaceName} with {methods.Count} methods"");
        }
    }
}
