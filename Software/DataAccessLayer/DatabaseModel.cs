using EntitiesLayer;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace DataAccessLayer
{
    public partial class DatabaseModel : DbContext
    {
        public DatabaseModel()
            : base("name=DatabaseModelConnection")
        {
        }

        public virtual DbSet<Assignee> Assignees { get; set; }
        public virtual DbSet<Attendee> Attendees { get; set; }
        public virtual DbSet<Meeting> Meetings { get; set; }
        public virtual DbSet<ProgressComment> ProgressComments { get; set; }
        public virtual DbSet<ProjectRole> ProjectRoles { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<TaskPriority> TaskPriorities { get; set; }
        public virtual DbSet<Task> Tasks { get; set; }
        public virtual DbSet<TaskStatus> TaskStatuses { get; set; }
        public virtual DbSet<TeamMember> TeamMembers { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Assignee>()
                .HasMany(e => e.ProgressComments)
                .WithRequired(e => e.Assignee)
                .HasForeignKey(e => new { e.AssigneeTaskId, e.AssigneeTeamMemberUserId, e.AssigneeTeamMemberProjectId })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Meeting>()
                .HasMany(e => e.Attendees)
                .WithRequired(e => e.Meeting)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProjectRole>()
                .HasMany(e => e.TeamMembers)
                .WithRequired(e => e.ProjectRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Project>()
                .Property(e => e.Budget)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Project>()
                .HasMany(e => e.Meetings)
                .WithRequired(e => e.Project)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Project>()
                .HasMany(e => e.Tasks)
                .WithRequired(e => e.Project)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Project>()
                .HasMany(e => e.TeamMembers)
                .WithRequired(e => e.Project)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TaskPriority>()
                .HasMany(e => e.Tasks)
                .WithRequired(e => e.TaskPriority)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Task>()
                .Property(e => e.Expenses)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Task>()
                .HasMany(e => e.Assignees)
                .WithRequired(e => e.Task)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TaskStatus>()
                .HasMany(e => e.Tasks)
                .WithRequired(e => e.TaskStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TeamMember>()
                .HasMany(e => e.Assignees)
                .WithRequired(e => e.TeamMember)
                .HasForeignKey(e => new { e.TeamMemberUserId, e.TeamMemberProjectId })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TeamMember>()
                .HasMany(e => e.Attendees)
                .WithRequired(e => e.TeamMember)
                .HasForeignKey(e => new { e.TeamMemberUserId, e.TeamMemberProjectId })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<User>()
                .HasMany(e => e.TeamMembers)
                .WithRequired(e => e.User)
                .WillCascadeOnDelete(false);
        }
    }
}
