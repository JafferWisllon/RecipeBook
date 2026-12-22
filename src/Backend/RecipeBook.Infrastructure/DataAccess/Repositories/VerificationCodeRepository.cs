using RecipeBook.Domain.Entities;
using RecipeBook.Domain.Repositories.VerificationCode;

namespace RecipeBook.Infrastructure.DataAccess.Repositories;

internal sealed class VerificationCodeRepository : IVerificationCodeWriteOnlyRepository
{
    private readonly RecipeBookDbContext _context;

    public VerificationCodeRepository(RecipeBookDbContext context)
    {
        _context = context;
    }

    public async Task Add(VerificationCode verificationCode) 
        => await _context.VerificationCodes.AddAsync(verificationCode);
}
