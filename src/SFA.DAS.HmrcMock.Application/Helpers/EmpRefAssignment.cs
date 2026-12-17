namespace SFA.DAS.HmrcMock.Application.Helpers;

public static class EmpRefAssignment
{
    public const string UnavailableEmpRef = "666/X6666";
    private const string UnavailableGatewayIdMarker = "6_6666";

    public static string For(string gatewayId)
    {
        return gatewayId.Contains(UnavailableGatewayIdMarker) ? UnavailableEmpRef : PayeReferenceGenerator.Generate();
    }
}
