using System.Text.Json;
using TYY.Editor.Document.Models;
using TYY.Editor.Document.Nodes;
using TYY.Editor.Document.Schema;
using TYY.Editor.Document.Serialization;
using Xunit;

namespace TYY.Editor.Document.Tests;

public sealed class DocumentSerializerTests
{
    private readonly DocumentSerializer _serializer = new();

    [Fact]
    public void RoundTrip_PreservesEmrDocumentTree()
    {
        var original = CreateSampleDocument();

        var json = _serializer.Serialize(original);
        var restored = _serializer.Deserialize(json);

        Assert.Equal("入院记录", restored.Metadata.Title);
        Assert.Single(restored.Children);

        var section = Assert.IsType<SectionNode>(restored.Children[0]);
        Assert.Equal("一般情况", section.Title);
        Assert.Collection(section.Children,
            node => Assert.IsType<HeadingNode>(node),
            node => Assert.IsType<ParagraphNode>(node),
            node => Assert.IsType<TableNode>(node));

        var paragraph = Assert.IsType<ParagraphNode>(section.Children[1]);
        var text = Assert.IsType<TextRunNode>(Assert.Single(paragraph.Children));
        Assert.Equal("患者因发热三天入院。", text.Content);
        Assert.True(text.Style.Bold);
    }

    [Fact]
    public void Serialize_WritesExplicitNodeDiscriminators()
    {
        var json = _serializer.Serialize(CreateSampleDocument());

        Assert.Contains("\"$type\": \"section\"", json);
        Assert.Contains("\"$type\": \"paragraph\"", json);
        Assert.Contains("\"$type\": \"text\"", json);
        Assert.DoesNotContain("\"type\":", json);
    }

    [Fact]
    public void Schema_RejectsTextDirectlyUnderDocument()
    {
        var document = new Document();
        document.Add(new TextRunNode { Content = "不合法的根节点文本" });

        var result = new DocumentSchema().Validate(document);

        Assert.False(result.IsValid);
        Assert.Contains(result.Issues, issue => issue.Code == "DOC006");
    }

    [Fact]
    public void Serializer_RejectsUnknownNodeDiscriminator()
    {
        const string json = """
        {
          "metadata": { "title": "测试", "schemaVersion": 1 },
          "children": [
            { "$type": "unknownNode", "id": "n1" }
          ]
        }
        """;

        Assert.Throws<JsonException>(() => _serializer.Deserialize(json));
    }

    [Fact]
    public void Serializer_RejectsInvalidDocumentBeforeWriting()
    {
        var document = new Document();
        var section = new SectionNode { Title = "病程记录" };
        section.Add(new HeadingNode { Level = 9 });
        document.Add(section);

        var exception = Assert.Throws<DocumentValidationException>(
            () => _serializer.Serialize(document));

        Assert.Contains(exception.Issues, issue => issue.Code == "DOC007");
    }

    [Fact]
    public void Schema_RejectsDuplicateNodeIds()
    {
        var document = new Document();
        var section = new SectionNode { Title = "主诉" };
        section.Add(new ParagraphNode { Id = "duplicate" });
        section.Add(new ParagraphNode { Id = "duplicate" });
        document.Add(section);

        var result = new DocumentSchema().Validate(document);

        Assert.Contains(result.Issues, issue => issue.Code == "DOC005");
    }

    private static Document CreateSampleDocument()
    {
        var document = new Document
        {
            Metadata = new DocumentMetadata
            {
                Title = "入院记录",
                DocumentCode = "ADMISSION-001",
                SchemaVersion = 1
            }
        };

        var section = new SectionNode { Title = "一般情况" };
        section.Add(new HeadingNode
        {
            Level = 2,
            Children =
            {
                new TextRunNode { Content = "主诉" }
            }
        });

        var paragraph = new ParagraphNode();
        paragraph.Add(new TextRunNode
        {
            Content = "患者因发热三天入院。",
            Style = new TextStyle { Bold = true, FontSizePt = 12 }
        });
        section.Add(paragraph);

        var table = new TableNode();
        var row = new TableRowNode { IsHeader = true };
        var cell = new TableCellNode();
        var cellParagraph = new ParagraphNode();
        cellParagraph.Add(new TextRunNode { Content = "项目" });
        cell.Add(cellParagraph);
        row.Add(cell);
        table.Add(row);
        section.Add(table);

        document.Add(section);
        return document;
    }
}
