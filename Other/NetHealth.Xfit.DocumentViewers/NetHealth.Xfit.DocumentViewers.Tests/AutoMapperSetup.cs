using AutoMapper;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Tests
{
    internal class AutoMapperSetup
    {
        private static readonly IMapper mapper;

        static AutoMapperSetup()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new DocumentMappings());
                cfg.AddProfile(new CommonTypeMappings());
                cfg.AddProfile(new SupportingTypeMappings());
            });

            config.AssertConfigurationIsValid();

            mapper = config.CreateMapper();
        }

        public static IMapper GetMapper()
        {
            return mapper;
        }
    }
}