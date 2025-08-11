using MofRoboReport.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MofRoboReport.Repositories
{
    public interface IDehInterface {
        public Task<bool> InsertAsync(int codemp, int codtpl, string codpla);
    }
    public class DehRepository : IDehInterface
    {
        private readonly EpaDbContext dbContext;
        public DehRepository(EpaDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<bool> InsertAsync(int codemp, int codtpl, string codpla)
        {
            try
            {
                var item = new DehDesprendiblesEnHumand
                {
                    DehCodemp = codemp,
                    DehCodtpl = codtpl,
                    DehCodigoPlanilla= codpla,
                    DehFechaGrabacion = DateTime.Now
                };

                await dbContext.DehDesprendiblesEnHumands.AddAsync(item);
                await dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex) {

                throw;
            }
        }
    }
}
