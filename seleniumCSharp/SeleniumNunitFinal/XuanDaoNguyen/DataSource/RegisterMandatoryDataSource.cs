using System.Collections;

public class RegisterMandatoryDataSource
{
    public static IEnumerable GetRegisterMandatoryData()
    {
        return JsonUtils.ReadJsonData<RegisterMandatoryData>(
            "TestData/RegisterAllData.json"
        );
    }
}