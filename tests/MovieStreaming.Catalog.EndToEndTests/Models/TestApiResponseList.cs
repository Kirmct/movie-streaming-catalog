namespace MovieStreaming.Catalog.EndToEndTests.Models;
public class TestApiResponseList<TOutputItem>
    : TestApiResponse<List<TOutputItem>>
{
    public TestApiResponseMeta? Meta { get; set; }

    public TestApiResponseList(List<TOutputItem> data) : base(data)
    {}
    public TestApiResponseList()
    {}
    public TestApiResponseList(
        List<TOutputItem> data,
        TestApiResponseMeta meta
    ) : base(data)
        => Meta = meta;
}

public class TestApiResponseMeta
{
    public TestApiResponseMeta(int currentPage, int perPage, int total)
    {
        CurrentPage = currentPage;
        PerPage = perPage;
        Total = total;
    }

    public int CurrentPage { get; set; }
    public int PerPage { get; set; }
    public int Total { get; set; }
}

public class TestApiResponse<TOutput>
{
    public TestApiResponse(TOutput data)
    {
        Data = data;
    }
    public TestApiResponse()
    {}

    public TOutput? Data { get;  set; }
}