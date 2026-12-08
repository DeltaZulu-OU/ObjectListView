using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BrightIdeasSoftware;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ObjectListView2022.Tests
{
    [STATestClass]
    public class VirtualListSizeTests
    {
        private const int LvmGetItemCount = 0x1004;

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

        [TestMethod]
        public void VirtualSizeUpdatesBeforeAndAfterHandleCreation()
        {
            using var list = CreateList();
            list.SetObjects(Enumerable.Range(0, 100).Select(i => i.ToString()).ToArray());
            Assert.AreEqual(100, list.GetItemCount());
            using var form = new Form();
            form.Controls.Add(list);
            form.CreateControl();
            _ = list.Handle;
            AssertCount(list, 100);
            list.ClearObjects();
            AssertCount(list, 0);
            list.SetObjects(new[] { "one", "two" });
            AssertCount(list, 2);
        }

        [TestMethod]
        public void VirtualSizeUpdatePreservesTopIndexWhenGrowingOrShrinkingAboveViewport()
        {
            using var form = new Form();
            using var list = CreateList();
            form.Controls.Add(list);
            form.CreateControl();
            _ = list.Handle;
            list.SetObjects(Enumerable.Range(0, 200).Select(i => i.ToString()).ToArray());
            list.ResizeForTest(150);
            list.TopItemIndex = 40;
            var top = list.TopItemIndex;
            Assert.IsTrue(top > 0, "The test must establish a nonzero scroll position.");

            list.ResizeForTest(180);
            AssertCount(list, 180);
            Assert.AreEqual(top, list.TopItemIndex);

            list.ResizeForTest(120);
            AssertCount(list, 120);
            Assert.AreEqual(top, list.TopItemIndex);
        }

        private static ProbeList CreateList()
        {
            var list = new ProbeList { View = View.Details, ShowGroups = false, Size = new Size(320, 180) };
            list.Columns.Add(new OLVColumn("Value", "") { Width = 200 });
            return list;
        }

        private static void AssertCount(ProbeList list, int expected)
        {
            Assert.AreEqual(expected, list.GetItemCount());
            Assert.AreEqual(expected, ((ListView)list).VirtualListSize);
            Assert.AreEqual(expected, SendMessage(list.Handle, LvmGetItemCount, IntPtr.Zero, IntPtr.Zero).ToInt32());
        }

        private sealed class ProbeList : FastObjectListView
        {
            public void ResizeForTest(int size) => SetVirtualListSize(size);
        }
    }
}
