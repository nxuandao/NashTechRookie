using System.Collections;

public class SearchDataSource
{
    public static IEnumerable GetSearchData()
    {
        return JsonUtils.ReadJsonData<SearchData>(
            "testData/searchData.json"
        );
    }
}