using RizgarOzan.TmpGlyphAudit;

public class CodePointRangeTests
{
    [Fact]
    public void Empty_input_has_no_description() =>
        Assert.Equal("", TextScan.DescribeAll(Array.Empty<uint>()));

    [Fact]
    public void One_code_point_is_not_a_range() =>
        Assert.Equal("U+0041 'A'", TextScan.DescribeAll(new uint[] { 'A' }));

    [Fact]
    public void Two_consecutive_code_points_are_not_a_range() =>
        Assert.Equal("U+0041 'A', U+0042 'B'", TextScan.DescribeAll(new uint[] { 'A', 'B' }));

    [Fact]
    public void Three_consecutive_code_points_form_a_range() =>
        Assert.Equal("U+0041–U+0043 'A'–'C' (3)", TextScan.DescribeAll(new uint[] { 'A', 'B', 'C' }));

    [Fact]
    public void Range_followed_by_a_single_code_point() =>
        Assert.Equal("U+0041–U+0043 'A'–'C' (3), U+005A 'Z'", TextScan.DescribeAll(new uint[] { 'Z', 'C', 'A', 'B', 'A' }));

    [Fact]
    public void Emoji_are_grouped_by_code_point_not_utf16_unit() =>
        Assert.Equal("U+1F600–U+1F602 '😀'–'😂' (3)", TextScan.DescribeAll(new uint[] { 0x1F600, 0x1F601, 0x1F602 }));

    [Fact]
    public void Only_text_font_summary_is_compacted()
    {
        var report = new AuditReport();
        report.Findings.Add(new Finding
        {
            Source = "Assets/Menu.prefab", Location = "Title", Font = "Main SDF",
            Missing = new SortedSet<uint> { 'A', 'B', 'C' }
        });
        Assert.Contains("Main SDF is missing 3: U+0041–U+0043 'A'–'C' (3)", report.ToText());
        Assert.Contains("Assets/Menu.prefab > Title: ABC", report.ToText());
        Assert.Equal("ABC", report.CharacterSet("Main SDF"));
        Assert.Contains("\"U+0041\", \"U+0042\", \"U+0043\"", report.ToJson());
    }
}
