using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class ProgressCommentService
    {
        public List<ProgressCommentView> GetAllCommentsByTaskId(int taskId)
        {
            using(var progressCommentRepository = new ProgressCommentRepository())
            {
                return progressCommentRepository.GetAllCommentsByTaskId(taskId).ToList();
            }
        }

        public int AddProgressComment(ProgressComment progressComment)
        {
            using (var progressCommentRepository = new ProgressCommentRepository())
            {
                return progressCommentRepository.Add(progressComment);
            }
        }
    }
}
