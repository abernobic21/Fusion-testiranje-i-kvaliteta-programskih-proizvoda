using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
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
        private readonly IProgressCommentRepository _progressCommentRepository; 
		public ProgressCommentService(IProgressCommentRepository progressCommentRepository)
		{
            _progressCommentRepository = progressCommentRepository;
		}

		public List<ProgressCommentView> GetAllCommentsByTaskId(int taskId)
        {
                return _progressCommentRepository.GetAllCommentsByTaskId(taskId).ToList();
        }

        public int AddProgressComment(ProgressComment progressComment)
        {
                return _progressCommentRepository.Add(progressComment);
            
        }
    }
}
