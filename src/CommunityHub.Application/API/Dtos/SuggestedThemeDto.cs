using System;
using System.Collections.Generic;
using System.Text;

public class SuggestedThemeDto
{
    public long Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string SuggestedByName { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
}
