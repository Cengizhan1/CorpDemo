using AutoMapper;
using NetStarter.Application.DTOs.File;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class FileEntityProfile : Profile
{
    public FileEntityProfile()
    {
        CreateMap<FileEntity, FileEntityDto>();
    }
}
