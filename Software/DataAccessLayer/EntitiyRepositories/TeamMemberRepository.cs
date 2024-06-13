using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer.EntitiyRepositories {
    public class TeamMemberRepository : Repository<TeamMember>, ITeamMemberRepository {
        public TeamMemberRepository() : base(new DatabaseModel()) {
        }

        public override int Update(TeamMember entity) {
            throw new NotImplementedException();
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<TeamMember> GetTeamMember(int userId, int projectId) {
            var query = from t in Entities.Include("ProjectRole")
                        where t.ProjectId == projectId && t.UserId == userId
                        select t;
            return query;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<TeamMember> GetTeamMembersByProjectId(int projectId) {
            var query = from t in Entities.Include("ProjectRole").Include("User")
                        where t.ProjectId == projectId && t.InviteAccepted
                        orderby t.ProjectRole.Name descending
                        select t;
            return query;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AddTeamMember(int userId, int projectId) {
            var user = Context.Users.SingleOrDefault(u => u.Id == userId);
            var project = Context.Projects.SingleOrDefault(p => p.Id == projectId);

            if (user == null || project == null) {
                return 0;
            }

            TeamMember teamMember = new TeamMember() {
                UserId = user.Id,
                ProjectId = project.Id,
                InviteAccepted = false,
                ProjectRoleId = 2
            };
            Entities.Add(teamMember);
            return SaveChanges();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AcceptInvitation(int userId, int projectId) {
            var teamMember = Entities.FirstOrDefault(t => t.UserId == userId && t.ProjectId == projectId);
            if (teamMember != null) {
                teamMember.InviteAccepted = true;
            }
            return SaveChanges();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int RejectInvitation(int userId, int projectId) {
            var teamMember = Entities.FirstOrDefault(t => t.UserId == userId && t.ProjectId == projectId);
            Entities.Remove(teamMember);
            return SaveChanges();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public override int Remove(TeamMember entity) {
            TeamMember teamMemberToDelete = Entities.FirstOrDefault(t => t.UserId == entity.UserId && t.ProjectId == entity.ProjectId);
            List<ProgressComment> commentsToRemove = new List<ProgressComment>();

            if (teamMemberToDelete != null) {
                foreach (var assignee in teamMemberToDelete.Assignees) {
                    foreach (var comment in assignee.ProgressComments) {
                        commentsToRemove.Add(comment);
                    }
                }
                Context.ProgressComments.RemoveRange(commentsToRemove);
                Context.Assignees.RemoveRange(teamMemberToDelete.Assignees);
                Context.Attendees.RemoveRange(teamMemberToDelete.Attendees);
                Entities.Attach(teamMemberToDelete);
                Entities.Remove(teamMemberToDelete);
                return SaveChanges();
            }

            return 0;
        }


        public IQueryable<TeamMember> GetProjectTeamMembers(int projectId) {
            var query = from t in Entities.Include("ProjectRole").Include("User")
                        where t.ProjectId == projectId
                        where t.ProjectId == projectId && t.InviteAccepted
                        select t;
            return query;
        }

    }
}
