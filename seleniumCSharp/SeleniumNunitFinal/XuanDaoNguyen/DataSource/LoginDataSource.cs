using System.Collections;

public class LoginDataSource
{
    public static IEnumerable GetLoginData()
    {
        return JsonUtils.ReadJsonData<LoginData>(
            "TestData/LoginData.json"
        );
    }
}