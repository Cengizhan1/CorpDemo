using NetStarter.Application.DTOs.SampleEntity;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.RestApi;

public class SampleEntityController
    : RestApiReadController<SampleEntity, SampleEntityDto, CreateSampleEntityRequest, UpdateSampleEntityRequest>
{
    public SampleEntityController(ISampleEntityService service) : base(service) { }
}
