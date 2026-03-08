using TreeNodeExerciseLibrary;

namespace TreeNodeExerciseMain
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public static string FileToString(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            return File.ReadAllText(filePath).ToString();
        }

        static int MinusCount(string line)
        {
            int count = 0;
            while (count < line.Length && line[count] == '-')
            {
                count++;
            }
            return count;
        }

        public static TreeNode<string> TreeFromVisualText(string[] lines, ref int lineIndex, int currentLevel)
        {
            string currentLine = lines[lineIndex];
            int levelFound = MinusCount(currentLine);
            string nodeName = currentLine.Substring(levelFound).Trim();


            var node = new TreeNode<string>();
            node.Value = nodeName;
            lineIndex++;


            while (lineIndex < lines.Length)
            {
                int livelloSuccessivo = MinusCount(lines[lineIndex]);

                if (livelloSuccessivo > currentLevel)
                    node.Children.Add(TreeFromVisualText(lines, ref lineIndex, currentLevel + 1));

                else if (livelloSuccessivo == currentLevel)
                    return node;

                else
                    return node;
            }

            return node;
        }

        public static TreeNode<string> TreeFromPairsText(string[] lines)
        {
            var nodes = new Dictionary<string, TreeNode<string>>();
            TreeNode<string> root = null;

            foreach (var line in lines)
            {
                string trimmedLine = line.Trim();
                var parts = trimmedLine.Split(" ");
                if (parts.Length == 0) continue;

                string childName = parts[0].Trim();
                string fatherName = parts.Length > 1 ? parts[1].Trim() : "";

                if (!nodes.ContainsKey(childName))
                {
                    nodes[childName] = new TreeNode<string>();
                    nodes[childName].Value = childName;
                }

                if (!string.IsNullOrEmpty(fatherName))
                {
                    if (!nodes.ContainsKey(fatherName))
                    {
                        nodes[fatherName] = new TreeNode<string>();
                        nodes[fatherName].Value = fatherName;
                    }

                    nodes[fatherName].Children.Add(nodes[childName]);
                }
                else
                    root = nodes[childName];

            }

            return root;
        }
    }
}
