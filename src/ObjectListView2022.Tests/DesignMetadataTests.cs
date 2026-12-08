using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using BrightIdeasSoftware;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ObjectListView2022.Tests
{
    [TestClass]
    public class DesignMetadataTests
    {
        [TestMethod]
        public void ColumnsEditorTypeResolves()
        {
            var property = TypeDescriptor.GetProperties(typeof(ObjectListView))[nameof(ObjectListView.Columns)];
            Assert.IsNotNull(property);

            var attribute = property.Attributes[typeof(EditorAttribute)] as EditorAttribute;
            Assert.IsNotNull(attribute);

            AssertObjectListViewTypeResolves(attribute.EditorTypeName);
        }

        [TestMethod]
        public void ImageOverlayConverterTypeResolves() => AssertConverterTypeResolves(typeof(ImageOverlay));

        [TestMethod]
        public void TextOverlayConverterTypeResolves() => AssertConverterTypeResolves(typeof(TextOverlay));

        [TestMethod]
        [DataRow(typeof(DataListView), nameof(DataListView.DataSource))]
        [DataRow(typeof(DataListView), nameof(DataListView.DataMember))]
        [DataRow(typeof(FastDataListView), nameof(FastDataListView.DataSource))]
        [DataRow(typeof(FastDataListView), nameof(FastDataListView.DataMember))]
        [DataRow(typeof(DataTreeListView), nameof(DataTreeListView.DataSource))]
        public void DataBoundPropertiesRemainDesignerSerializable(Type controlType, string propertyName)
        {
            var property = TypeDescriptor.GetProperties(controlType)[propertyName];
            Assert.IsNotNull(property);

            var attribute = property.Attributes[typeof(DesignerSerializationVisibilityAttribute)]
                as DesignerSerializationVisibilityAttribute;
            Assert.IsNotNull(attribute);
            Assert.AreEqual(DesignerSerializationVisibility.Visible, attribute.Visibility);
        }

        [TestMethod]
        public void ObjectListViewMetadataDoesNotReferenceMissingBrightIdeasSoftwareTypes()
        {
            var assembly = typeof(ObjectListView).Assembly;
            var unresolved = new List<string>();

            foreach (var type in assembly.GetTypes())
            {
                InspectAttributes(assembly, type.CustomAttributes, type.FullName, unresolved);

                foreach (var member in type.GetMembers(BindingFlags.Public | BindingFlags.NonPublic |
                                                        BindingFlags.Instance | BindingFlags.Static))
                {
                    InspectAttributes(assembly, member.CustomAttributes,
                        type.FullName + "." + member.Name, unresolved);
                }
            }

            Assert.IsEmpty(unresolved,
                "Unresolved ObjectListView metadata type references:" + Environment.NewLine +
                string.Join(Environment.NewLine, unresolved));
        }

#if !NETFRAMEWORK
        [TestMethod]
        [DataRow(typeof(HyperlinkStyle), nameof(HyperlinkStyle.Normal), DesignerSerializationVisibility.Content)]
        [DataRow(typeof(HyperlinkStyle), nameof(HyperlinkStyle.Over), DesignerSerializationVisibility.Content)]
        [DataRow(typeof(HyperlinkStyle), nameof(HyperlinkStyle.Visited), DesignerSerializationVisibility.Content)]
        [DataRow(typeof(HeaderFormatStyle), nameof(HeaderFormatStyle.Hot), DesignerSerializationVisibility.Content)]
        [DataRow(typeof(HeaderFormatStyle), nameof(HeaderFormatStyle.Normal), DesignerSerializationVisibility.Content)]
        [DataRow(typeof(HeaderFormatStyle), nameof(HeaderFormatStyle.Pressed), DesignerSerializationVisibility.Content)]
        [DataRow(typeof(TreeListView.TreeRenderer), nameof(TreeListView.TreeRenderer.LinePen), DesignerSerializationVisibility.Hidden)]
        [DataRow(typeof(BooleanCellEditor2), nameof(BooleanCellEditor2.Value), DesignerSerializationVisibility.Hidden)]
        [DataRow(typeof(ColumnButtonRenderer), nameof(ColumnButtonRenderer.ButtonPadding), DesignerSerializationVisibility.Visible)]
        public void ModernDesignerSerializationMetadataMatchesIntent(Type type, string name, DesignerSerializationVisibility expected)
        {
            var property = TypeDescriptor.GetProperties(type)[name];
            Assert.IsNotNull(property);
            Assert.AreEqual(expected, property.SerializationVisibility);
        }

        [TestMethod]
        [DataRow(typeof(ObjectListView), nameof(ObjectListView.CheckBoxes), false)]
        [DataRow(typeof(TreeListView.TreeRenderer), nameof(TreeListView.TreeRenderer.IsShowGlyphs), true)]
        [DataRow(typeof(TreeListView.TreeRenderer), nameof(TreeListView.TreeRenderer.IsShowLines), true)]
        [DataRow(typeof(TreeListView.TreeRenderer), nameof(TreeListView.TreeRenderer.UseTriangles), false)]
        public void ModernDesignerBooleanDefaultsAreExplicit(Type type, string name, bool expected)
        {
            var property = TypeDescriptor.GetProperties(type)[name];
            Assert.IsNotNull(property);
            var attribute = property.Attributes[typeof(DefaultValueAttribute)] as DefaultValueAttribute;
            Assert.IsNotNull(attribute);
            Assert.AreEqual(expected, attribute.Value);
        }
#endif

        private static void AssertConverterTypeResolves(Type decoratedType)
        {
            var attribute = TypeDescriptor.GetAttributes(decoratedType)[typeof(TypeConverterAttribute)] as TypeConverterAttribute;
            Assert.IsNotNull(attribute);
            AssertObjectListViewTypeResolves(attribute.ConverterTypeName);
        }

        private static void InspectAttributes(Assembly assembly,
            IEnumerable<CustomAttributeData> attributes,
            string owner,
            ICollection<string> unresolved)
        {
            foreach (var attribute in attributes)
            {
                if (attribute.AttributeType != typeof(EditorAttribute) &&
                    attribute.AttributeType != typeof(TypeConverterAttribute))
                {
                    continue;
                }

                foreach (var argument in attribute.ConstructorArguments.Where(x => x.ArgumentType == typeof(string)))
                {
                    var typeName = argument.Value as string;
                    if (string.IsNullOrWhiteSpace(typeName) ||
                        !typeName.StartsWith("BrightIdeasSoftware.", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    if (ResolveType(assembly, typeName) == null)
                    {
                        unresolved.Add(owner + " -> " + typeName);
                    }
                }
            }
        }

        private static void AssertObjectListViewTypeResolves(string typeName)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(typeName));
            Assert.IsNotNull(ResolveType(typeof(ObjectListView).Assembly, typeName),
                "Could not resolve metadata type '" + typeName + "'.");
        }

        private static Type ResolveType(Assembly assembly, string typeName)
        {
            var unqualifiedName = typeName.Split(',')[0].Trim();
            return assembly.GetType(unqualifiedName, false);
        }
    }
}
