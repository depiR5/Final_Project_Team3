using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;

namespace Demo_BLL.Repositories
{
    internal class ModelRepository : IModelRepository // you must change [name] to the [model name] you want to use 
    {
        private readonly AppDbContext _dbContext;
        public ModelRepository(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;
        }
        // Implement the Interface methods here for the model you want to use
    }
}
