using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories
{
    public class ProjectRepository : Repository<Project>
    {
        public ProjectRepository() : base(new DatabaseModel())
        {
        }

        public override int Update(Project entity)
        {
            Project existingProject = Entities.SingleOrDefault(p => p.Id == entity.Id);
            existingProject.Name = entity.Name;
            existingProject.Description = entity.Description;
            existingProject.Budget = entity.Budget;
            return SaveChanges();
        }


        public override int Remove(Project entity) {
            Project projectToDelete = Entities.Include(p => p.TeamMembers).SingleOrDefault(p => p.Id == entity.Id);
            
            if (projectToDelete != null) {
                var commentsToRemove = Context.ProgressComments.Where(comment => comment.AssigneeTeamMemberProjectId == projectToDelete.Id);

                var tasksToRemove = Context.Tasks.Where(task => task.ProjectId == projectToDelete.Id);
                var teamMemberToRemove = Context.TeamMembers.Where(t => t.ProjectId == projectToDelete.Id);
                var assigneesToRemove = Context.Assignees.Where (a=>a.TeamMemberProjectId==projectToDelete.Id);
                var attendeesToRemove = Context.Attendees.Where(a => a.TeamMemberProjectId == projectToDelete.Id);
                var meetingsToRemove = Context.Meetings.Where(m => m.ProjectId == projectToDelete.Id);

                Context.ProgressComments.RemoveRange(commentsToRemove);
                Context.Assignees.RemoveRange(assigneesToRemove);
                Context.Tasks.RemoveRange(tasksToRemove);
                Context.Attendees.RemoveRange(attendeesToRemove);
                Context.Meetings.RemoveRange(meetingsToRemove);
                Context.TeamMembers.RemoveRange(projectToDelete.TeamMembers);

                Entities.Attach(projectToDelete);
                Entities.Remove(projectToDelete);
                return SaveChanges();
            }
            return 0;
        }

        public int FinishProject(int projectId) {
            var project = Context.Projects.FirstOrDefault(e =>e.Id == projectId);
            project.FinishDate = DateTime.Now;
            project.Finished = true;
            return SaveChanges();
        }

        public IQueryable<Project> GetProjectsByUserId(int userId) {
            var query = from p in Context.Projects
                        from tm in Context.TeamMembers
                        where p.Id == tm.ProjectId && tm.UserId == userId && p.Finished == false && tm.InviteAccepted == true
                        select p;
            return query;
        }
        public IQueryable<Project> GetUserProjectsByUserProjectRole(int userId, int projectRoleId) {
            var query = from p in Context.Projects
                        from tm in Context.TeamMembers
                        where p.Id == tm.ProjectId && tm.UserId == userId && p.Finished == false && tm.InviteAccepted == true && tm.ProjectRoleId == projectRoleId
                        select p;
            return query;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"> Given project must have one Team member to be added to the database because project shouldn't exist without a project leader.</param>
        /// <returns></returns>
        public override int Add(Project entity)
        {
            var projectRoleId = entity.TeamMembers.First().ProjectRole.Id;
            var userId = entity.TeamMembers.First().User.Id;

            var projectRole = Context.ProjectRoles.SingleOrDefault(c => c.Id == projectRoleId);
            var user = Context.Users.SingleOrDefault(u => u.Id == userId);

            var teamMember = new TeamMember
            {
                User = user,
                ProjectRole = projectRole,
                InviteAccepted = true
            };

            var project = new Project
            {
                Name = entity.Name,
                Deadline = entity.Deadline,
                Budget = entity.Budget,
                Description = entity.Description,
                Finished = false,
                StartDate = entity.StartDate,
            };

            project.TeamMembers.Add(teamMember);

            Entities.Add(project);

            return SaveChanges();
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<UnfinishedProjectView> GetUnfinishedProjectsAsViewsByUserId(int userId)
        {
            var quuery = from p in Entities
                         where p.TeamMembers.Any(t => t.UserId == userId && t.InviteAccepted==true) && p.Finished == false
                         select new UnfinishedProjectView
                         {
                             Name = p.Name,
                             Description = p.Description,
                             StartDate = p.StartDate


                         };
            return quuery;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<FinishedProjectView> GetFinishedProjectsAsViewsByUserId(int userId)
        {
            var quuery = from p in Entities
                         where p.TeamMembers.Any(t => t.UserId == userId && t.InviteAccepted == true) && p.Finished == true
                         select new FinishedProjectView
                         {
                             Name = p.Name,
                             Description = p.Description,
                             StartDate = p.StartDate,
                             FinishDate = p.FinishDate

                         }; ;
            return quuery;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<Project> GetProjectById(int projectId)
        {
            var quuery = from p in Entities where p.Id ==projectId select p;
            return quuery;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public IQueryable<Project> GetAllInvitations(int userId)
        {
            var query = from p in Entities
                        from tm in Context.TeamMembers
                        where tm.UserId == userId && tm.InviteAccepted == false && tm.ProjectId == p.Id
                        select p;
            return query;
        }

        public IQueryable<Project> GetFinishedProjectsByUserIdAndProjectRoleId(int userId, int projectRoleId) 
        {
            var quuery = from p in Entities
                         where p.TeamMembers.Any(t => t.UserId == userId && t.InviteAccepted == true && t.ProjectRoleId == projectRoleId) && p.Finished == true
                         select p;
            return quuery;
        }
    }
}
