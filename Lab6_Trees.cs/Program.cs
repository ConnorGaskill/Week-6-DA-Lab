using Week6_TreeToolkit;

namespace Lab6_Trees.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode tree = TreeNode.BuildTeachingTree();

            List<int> list = new List<int>();


            TreeNode.Inorder(tree, list);

            Console.WriteLine("In order:\n");

            foreach (int i in list) 
                Console.WriteLine(i);

            list.Clear();

            TreeNode.Postorder(tree, list);

            Console.WriteLine("\nPostorder:\n");

            foreach (int i in list)
                Console.WriteLine(i);

            list.Clear();

            TreeNode.Preorder(tree, list);

            Console.WriteLine("\nPreorder:\n");

            foreach (int i in list)
                Console.WriteLine(i);

        }
    }
}
