using AutoMapper;
using Stage.Core.Data;

namespace Stage.Core.Services;

public class BaseService
{
    protected readonly MasterDbContext _context;
    protected readonly IMapper _mapper;

    public BaseService(MasterDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
}