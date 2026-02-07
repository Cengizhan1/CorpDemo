using NetStarter.Application.DTOs.SampleEntity;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface ISampleEntityService
    : ICrudService<SampleEntity, SampleEntityDto, CreateSampleEntityRequest, UpdateSampleEntityRequest>
{
}
