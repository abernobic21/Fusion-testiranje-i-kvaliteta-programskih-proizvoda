using EntitiesLayer;
using EntitiesLayer.Views;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces
{
	public interface IProgressCommentRepository
	{
		int Add(ProgressComment entity);
		IQueryable<ProgressCommentView> GetAllCommentsByTaskId(int taskId);
		int Update(ProgressComment entity);
	}
}