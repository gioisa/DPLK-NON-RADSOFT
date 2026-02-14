using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Shared.Model;

public enum SortTypeEnum
{
    ASC,
    DESC
}

public class FilterRequest
{
    public string Field { get; set; }
    public string Search { get; set; }

    public FilterRequest()
    {
    }

    public FilterRequest(string field, string search)
    {
        Field = field;
        Search = search;
    }
}

public class SortRequest
{
    public string Field { get; set; }
    public SortTypeEnum Type { get; set; }

    public SortRequest()
    {
    }

    public SortRequest(string field, SortTypeEnum type)
    {
        Field = field;
        Type = type;
    }
}

public class ListRequest
{
    public List<FilterRequest> Filter { get; set; }
    [Required]
    public SortRequest Sort { get; set; }
    public int? Start { get; set; }
    public int? Length { get; set; }

    public ListRequest()
    {
        Filter = [];
    }
}
