// Week6_TreeToolkit.Tests/TraversalAndMetricsDemo.cs
using System.Collections.Generic;
using Week6_TreeToolkit;
using Xunit;

namespace Week6_TreeToolkit.Tests
{
    public class TraversalAndMetricsDemo
    {
        [Fact]
        public void Traversals_MatchLectureOutputs()
        {
            var root = TreeNode.BuildTeachingTree();

            var inorder = new List<int>();
            TreeNode.Inorder(root, inorder);
            Assert.Equal(new[] { 3, 27, 9, 38, 43 }, inorder);

            var preorder = new List<int>();
            TreeNode.Preorder(root, preorder);
            Assert.Equal(new[] { 38, 27, 3, 9, 43 }, preorder);

            var postorder = new List<int>();
            TreeNode.Postorder(root, postorder);
            Assert.Equal(new[] { 3, 9, 27, 43, 38 }, postorder);
        }

        [Fact]
        public void Height_And_Depth_OnTeachingTree()
        {
            var root = TreeNode.BuildTeachingTree();

            // Height (edges): longest root→leaf path 38→27→3 (or 38→27→9) has 2 edges
            Assert.Equal(2, TreeNode.Height(root));

            // Depth from root (edges)
            // depth(38)=0, depth(27)=1, depth(43)=1, depth(3)=2, depth(9)=2
            Assert.Equal(0, TreeNode.Depth(root, 38));
            Assert.Equal(1, TreeNode.Depth(root, 27));
            Assert.Equal(1, TreeNode.Depth(root, 43));
            Assert.Equal(2, TreeNode.Depth(root, 3));
            Assert.Equal(2, TreeNode.Depth(root, 9));
        }
    }
}