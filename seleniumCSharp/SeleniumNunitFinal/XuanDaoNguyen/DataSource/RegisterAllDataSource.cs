using System.Collections;

public class RegisterAllDataSource
{
    public static IEnumerable GetRegisterAllData()
    {
        return JsonUtils.ReadJsonData<RegisterData>(
            "TestData/RegisterAllData.json"
        );
    }
}