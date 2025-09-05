using lng_api.Commons.Constants;
using Microsoft.AspNetCore.OData;

namespace lng_api.Extensions
{
    public static class ServiceCollectionODataExtensions
    {
        public static void RegisterOData(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddControllers()
                .AddOData(options => options
                .Select()
                .Filter()
                .OrderBy()
                .SetMaxTop(GlobalConstants.ODataMaxTop)
                .Count()
                .Expand()
            );
        }
    }
}
