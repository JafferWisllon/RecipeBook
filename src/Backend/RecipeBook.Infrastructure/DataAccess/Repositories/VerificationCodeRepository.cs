using Microsoft.EntityFrameworkCore;
using RecipeBook.Domain.Entities;
using RecipeBook.Domain.Enums;
using RecipeBook.Domain.Repositories.VerificationCode;

namespace RecipeBook.Infrastructure.DataAccess.Repositories;

internal sealed class VerificationCodeRepository : IVerificationCodeWriteOnlyRepository, IVerificationCodeReadOnlyRepository
{
    private readonly RecipeBookDbContext _context;

    public VerificationCodeRepository(RecipeBookDbContext context)
    {
        _context = context;
    }

    public async Task Replace(VerificationCode verificationCode)
    {
        var existingCodes = await _context.VerificationCodes
            .Where(code => code.UserId == verificationCode.UserId && code.Type == verificationCode.Type)
            .ToListAsync();

        _context.VerificationCodes.RemoveRange(existingCodes);

        await _context.VerificationCodes.AddAsync(verificationCode);
    }

    public async Task Delete(VerificationCode verificationCode)
    {
        await _context.VerificationCodes
            .Where(code => code.Id == verificationCode.Id)
            .ExecuteDeleteAsync();
    }

    public async Task<VerificationCode?> Get(Guid userId, string code, VerificationCodeType type)
    {
        return await _context.VerificationCodes
            .AsNoTracking()
            .SingleOrDefaultAsync(vericationCode => 
                vericationCode.UserId == userId &&
                vericationCode.Code == code &&
                vericationCode.Type == type);
    }

    
}
