using System.Configuration;
using System.Data.SqlClient;
namespace BusinessLogic.IntegrationTests
{
    internal class DatabaseHelper
    {
        private static SqlConnection _connection;

        public static void ResetDatabase()
        {
            Connect();
            DropTables();
            CreateTables();
            InsertData();
            Disconnect();
        }

        private static void Disconnect()
        {
            if (_connection != null && _connection.State != System.Data.ConnectionState.Closed)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

        private static void Connect()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DatabaseModelConnection"].ConnectionString;
            _connection = new SqlConnection(connectionString);
            _connection.Open();
        }

        private static void DropTables()
        {
            DropProgressCommentsTable();
            DropAssigneesTable();
            DropTasksTable();
            DropAttendeesTable();
            DropMeetingsTable();
            DropTeamMembersTable();
            DropProjectsTable();
            DropUsersTable();
        }

        private static void CreateTables()
        {
            CreateUsersTable();
            CreateProjectsTable();
            CreateTeamMembersTable();
            CreateMeetingsTable();
            CreateAttendeesTable();
            CreateTasksTable();
            CreateAssigneesTable();
            CreateProgressCommentsTable();
        }

        private static void InsertData()
        {
            InsertDataIntoUsers();
            InsertDataIntoProjects();
            InsertDataIntoTeamMembers();
            InsertDataIntoTasks();
            InsertDataIntoAssigness();
            InsertDataIntoProgressComments();
            InsertDataIntoMeetings();
            InsertDataIntoAttendees();
        }

        private static void ExecuteSqlCommand(string sqlCommand)
        {
            using (SqlCommand command = new SqlCommand(sqlCommand, _connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void DropAssigneesTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				ALTER TABLE [dbo].[Assignees] DROP CONSTRAINT [FK_Assignees_Toteam_members]
				ALTER TABLE [dbo].[Assignees] DROP CONSTRAINT [FK_assignees_tasks]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Assignees]') AND type in (N'U'))
				DROP TABLE [dbo].[Assignees]
				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateAssigneesTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[Assignees](
					[TaskId] [int] NOT NULL,
					[TeamMemberUserId] [int] NOT NULL,
					[TeamMemberProjectId] [int] NOT NULL,
				PRIMARY KEY CLUSTERED 
				(
					[TaskId] ASC,
					[TeamMemberUserId] ASC,
					[TeamMemberProjectId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY]
				ALTER TABLE [dbo].[Assignees]  WITH CHECK ADD  CONSTRAINT [FK_assignees_tasks] FOREIGN KEY([TaskId])
				REFERENCES [dbo].[Tasks] ([Id])
				ALTER TABLE [dbo].[Assignees] CHECK CONSTRAINT [FK_assignees_tasks]
				ALTER TABLE [dbo].[Assignees]  WITH CHECK ADD  CONSTRAINT [FK_Assignees_Toteam_members] FOREIGN KEY([TeamMemberUserId], [TeamMemberProjectId])
				REFERENCES [dbo].[TeamMembers] ([UserId], [ProjectId])
				ALTER TABLE [dbo].[Assignees] CHECK CONSTRAINT [FK_Assignees_Toteam_members]

				";
            ExecuteSqlCommand(sql);
        }
        private static void DropAttendeesTable()
        {
            string sql = @"

                USE [RPP2324_T14_DB]
				ALTER TABLE [dbo].[Attendees] DROP CONSTRAINT [FK_attendees_Toteam_members]
				ALTER TABLE [dbo].[Attendees] DROP CONSTRAINT [FK_attendees_Tomeetings]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Attendees]') AND type in (N'U'))
				DROP TABLE [dbo].[Attendees]

				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateAttendeesTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[Attendees](
					[MeetingId] [int] NOT NULL,
					[TeamMemberUserId] [int] NOT NULL,
					[TeamMemberProjectId] [int] NOT NULL,
					[Attended] [bit] NULL,
				PRIMARY KEY CLUSTERED 
				(
					[MeetingId] ASC,
					[TeamMemberUserId] ASC,
					[TeamMemberProjectId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY]
				ALTER TABLE [dbo].[Attendees]  WITH CHECK ADD  CONSTRAINT [FK_attendees_Tomeetings] FOREIGN KEY([MeetingId])
				REFERENCES [dbo].[Meetings] ([Id])
				ALTER TABLE [dbo].[Attendees] CHECK CONSTRAINT [FK_attendees_Tomeetings]
				ALTER TABLE [dbo].[Attendees]  WITH CHECK ADD  CONSTRAINT [FK_attendees_Toteam_members] FOREIGN KEY([TeamMemberUserId], [TeamMemberProjectId])
				REFERENCES [dbo].[TeamMembers] ([UserId], [ProjectId])
				ALTER TABLE [dbo].[Attendees] CHECK CONSTRAINT [FK_attendees_Toteam_members]
				";
            ExecuteSqlCommand(sql);
        }

        private static void DropMeetingsTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				ALTER TABLE [dbo].[Meetings] DROP CONSTRAINT [FK_meetings_projects]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Meetings]') AND type in (N'U'))
				DROP TABLE [dbo].[Meetings]
				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateMeetingsTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[Meetings](
					[Id] [int] IDENTITY(1,1) NOT NULL,
					[ProjectId] [int] NOT NULL,
					[Subject] [nvarchar](255) NOT NULL,
					[Description] [nvarchar](255) NULL,
					[Record] [nvarchar](max) NULL,
					[FinishTime] [datetime] NULL,
					[HoldingTime] [datetime] NOT NULL,
				PRIMARY KEY CLUSTERED 
				(
					[Id] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
				ALTER TABLE [dbo].[Meetings]  WITH CHECK ADD  CONSTRAINT [FK_meetings_projects] FOREIGN KEY([ProjectId])
				REFERENCES [dbo].[Projects] ([Id])
				ALTER TABLE [dbo].[Meetings] CHECK CONSTRAINT [FK_meetings_projects]
				";
            ExecuteSqlCommand(sql);
        }


        private static void DropProjectsTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Projects]') AND type in (N'U'))
				DROP TABLE [dbo].[Projects]
				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateProjectsTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[Projects](
					[Id] [int] IDENTITY(1,1) NOT NULL,
					[Name] [nvarchar](255) NOT NULL,
					[Description] [nvarchar](max) NULL,
					[Budget] [decimal](10, 2) NULL,
					[Deadline] [date] NULL,
					[Finished] [bit] NOT NULL,
					[FinishDate] [date] NULL,
					[StartDate] [date] NULL,
				PRIMARY KEY CLUSTERED 
				(
					[Id] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
				";
            ExecuteSqlCommand(sql);
        }

        private static void DropTasksTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [FK_tasks_task_status]
				ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [FK_tasks_task_priorities]
				ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [FK_tasks_projects]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') AND type in (N'U'))
				DROP TABLE [dbo].[Tasks]
				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateTasksTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[Tasks](
					[Id] [int] IDENTITY(1,1) NOT NULL,
					[ProjectId] [int] NOT NULL,
					[Name] [nvarchar](255) NOT NULL,
					[Description] [nvarchar](500) NULL,
					[Deadline] [datetime] NULL,
					[TaskStatusId] [int] NOT NULL,
					[TaskPriorityId] [int] NOT NULL,
					[Expenses] [decimal](10, 2) NULL,
					[StartTime] [datetime] NULL,
					[FinishTime] [datetime] NULL,
				PRIMARY KEY CLUSTERED 
				(
					[Id] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY]
				ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_tasks_projects] FOREIGN KEY([ProjectId])
				REFERENCES [dbo].[Projects] ([Id])
				ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_tasks_projects]
				ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_tasks_task_priorities] FOREIGN KEY([TaskPriorityId])
				REFERENCES [dbo].[TaskPriorities] ([Id])
				ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_tasks_task_priorities]
				ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_tasks_task_status] FOREIGN KEY([TaskStatusId])
				REFERENCES [dbo].[TaskStatuses] ([Id])
				ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_tasks_task_status]
				";
            ExecuteSqlCommand(sql);
        }


        private static void DropProgressCommentsTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				ALTER TABLE [dbo].[ProgressComments] DROP CONSTRAINT [FK_Progress_comments_ToAssignees]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProgressComments]') AND type in (N'U'))
				DROP TABLE [dbo].[ProgressComments]
				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateProgressCommentsTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[ProgressComments](
					[Id] [int] IDENTITY(1,1) NOT NULL,
					[AssigneeTaskId] [int] NOT NULL,
					[AssigneeTeamMemberUserId] [int] NOT NULL,
					[AssigneeTeamMemberProjectId] [int] NOT NULL,
					[Comment] [nvarchar](255) NOT NULL,
					[Date] [datetime] NOT NULL,
				PRIMARY KEY CLUSTERED 
				(
					[Id] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY]
				ALTER TABLE [dbo].[ProgressComments]  WITH CHECK ADD  CONSTRAINT [FK_Progress_comments_ToAssignees] FOREIGN KEY([AssigneeTaskId], [AssigneeTeamMemberUserId], [AssigneeTeamMemberProjectId])
				REFERENCES [dbo].[Assignees] ([TaskId], [TeamMemberUserId], [TeamMemberProjectId])
				ALTER TABLE [dbo].[ProgressComments] CHECK CONSTRAINT [FK_Progress_comments_ToAssignees]
				";
            ExecuteSqlCommand(sql);
        }


        private static void DropTeamMembersTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				ALTER TABLE [dbo].[TeamMembers] DROP CONSTRAINT [FK_TeamMembers_ToProjectRoles]
				ALTER TABLE [dbo].[TeamMembers] DROP CONSTRAINT [FK_team_members_users]
				ALTER TABLE [dbo].[TeamMembers] DROP CONSTRAINT [FK_team_members_projects]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TeamMembers]') AND type in (N'U'))
				DROP TABLE [dbo].[TeamMembers]
				";
            ExecuteSqlCommand(sql);
        }

        private static void CreateTeamMembersTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[TeamMembers](
					[UserId] [int] NOT NULL,
					[ProjectId] [int] NOT NULL,
					[InviteAccepted] [bit] NOT NULL,
					[ProjectRoleId] [int] NOT NULL,
				PRIMARY KEY CLUSTERED 
				(
					[UserId] ASC,
					[ProjectId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY]
				ALTER TABLE [dbo].[TeamMembers]  WITH CHECK ADD  CONSTRAINT [FK_team_members_projects] FOREIGN KEY([ProjectId])
				REFERENCES [dbo].[Projects] ([Id])
				ALTER TABLE [dbo].[TeamMembers] CHECK CONSTRAINT [FK_team_members_projects]
				ALTER TABLE [dbo].[TeamMembers]  WITH CHECK ADD  CONSTRAINT [FK_team_members_users] FOREIGN KEY([UserId])
				REFERENCES [dbo].[Users] ([Id])
				ALTER TABLE [dbo].[TeamMembers] CHECK CONSTRAINT [FK_team_members_users]
				ALTER TABLE [dbo].[TeamMembers]  WITH CHECK ADD  CONSTRAINT [FK_TeamMembers_ToProjectRoles] FOREIGN KEY([ProjectRoleId])
				REFERENCES [dbo].[ProjectRoles] ([Id])
				ALTER TABLE [dbo].[TeamMembers] CHECK CONSTRAINT [FK_TeamMembers_ToProjectRoles]
				";
            ExecuteSqlCommand(sql);
        }


        private static void DropUsersTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
				DROP TABLE [dbo].[Users]
									";
            ExecuteSqlCommand(sql);
        }

        private static void CreateUsersTable()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				SET ANSI_NULLS ON
				SET QUOTED_IDENTIFIER ON
				CREATE TABLE [dbo].[Users](
					[Id] [int] IDENTITY(1,1) NOT NULL,
					[Email] [nvarchar](244) NOT NULL,
					[Username] [nvarchar](30) NOT NULL,
					[Password] [nvarchar](500) NOT NULL,
					[RegistrationDate] [datetime] NOT NULL,
					[OpenProfile] [bit] NOT NULL,
					[SecretKey] [varbinary](max),
					[FailedLoginAttempts] [nvarchar](3) DEFAULT 0
				PRIMARY KEY CLUSTERED 
				(
					[Id] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
				UNIQUE NONCLUSTERED 
				(
					[Username] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
				UNIQUE NONCLUSTERED 
				(
					[Email] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
				) ON [PRIMARY]
									";
            ExecuteSqlCommand(sql);
        }

        private static void InsertDataIntoUsers()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[Users] ([Email] ,[Username] ,[Password] ,[RegistrationDate] ,[OpenProfile]) VALUES 
				('ivan@gmail.com','Ivan','1234','6.11.2024',1),
				('livaja@gmail.com','Livaja','1234','6.11.2024',1),
				('korisnik@gmail.com','Korisnik','1234','6.11.2024',1)";
            ExecuteSqlCommand(sql);
        }
        private static void InsertDataIntoProjects()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[Projects] ([Name] ,[Description] ,[Budget] ,[Deadline] ,[Finished] ,[FinishDate] ,[StartDate]) VALUES
				('Projekat 1', 'Ovo je projekat', 1000, '1.1.2024', 1, '1.1.2024','1.1.2024'),
				('Projekat 2', 'Ovo je drugi projekat', 1500, '2024-02-01', 0, NULL, '2024-02-01'),
				('Projekat 3', 'Ovo je treci projekat', 1500, '2024-02-01', 0, NULL, '2024-02-01')";

            ExecuteSqlCommand(sql);
        }
        private static void InsertDataIntoTeamMembers()
        {
            string sql = @"

                USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[TeamMembers] ([UserId] ,[ProjectId] ,[InviteAccepted] ,[ProjectRoleId]) VALUES
				(1, 1, 1, 1),
				(1, 2, 1, 1),
				(2, 1, 0, 2),
				(1, 3, 0, 1),
				(3, 2, 1, 2)";
            ExecuteSqlCommand(sql);
        }
        private static void InsertDataIntoTasks()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[Tasks] ([ProjectId] ,[Name] ,[Description] ,[Deadline] ,[TaskStatusId] ,[TaskPriorityId] ,[Expenses] ,[StartTime] ,[FinishTime]) VALUES
				(1, 'Zadatak 1', 'Opis prvog zadatka', '1.1.2024', 1, 1, 10, '1.1.2024', '1.1.2024'),
				(1, 'Zadatak 2', 'Opis drugpg zadatka', '1.1.2024', 2, 1, 0, '1.1.2024', '1.1.2024'),
				(1, 'Zadatak 3', 'Opis treceg zadatka', '1.1.2024', 2, 1, 0, '1.1.2024', '1.1.2024'),
				(2, 'Zadatak 4', 'Opis cetvrtog zadatka', '1.1.2024', 2, 1, 0, '1.1.2024', '1.1.2024')";
            ExecuteSqlCommand(sql);
        }
        private static void InsertDataIntoAssigness()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[Assignees] ([TaskId] ,[TeamMemberUserId] ,[TeamMemberProjectId]) VALUES 
				(1, 1, 1), (1, 2, 1)";
            ExecuteSqlCommand(sql);
        }
        private static void InsertDataIntoProgressComments()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[ProgressComments] ([AssigneeTaskId] ,[AssigneeTeamMemberUserId] ,[AssigneeTeamMemberProjectId] ,[Comment] ,[Date]) VALUES
				(1, 1, 1, 'Komentar', '1.1.2024')";
            ExecuteSqlCommand(sql);
        }

        private static void InsertDataIntoMeetings()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[Meetings] ([ProjectId] ,[Subject] ,[Description] ,[Record] ,[FinishTime] ,[HoldingTime]) VALUES
				(1, 'Prvi sastanak','Opis', 'Zapis', '1.1.2024', '1.1.2024'), (2, 'Drugi sastanak','Opis', 'Zapis', NULL , '1.1.2024'), (2, 'Treci sastanak','Opis', 'Zapis', NULL , '1.1.2024')";
            ExecuteSqlCommand(sql);
        }

        private static void InsertDataIntoAttendees()
        {
            string sql = @"
				USE [RPP2324_T14_DB]
				INSERT INTO [dbo].[Attendees] ([MeetingId] ,[TeamMemberUserId] ,[TeamMemberProjectId] ,[Attended]) VALUES
				(1, 1, 1, 1), (1, 2, 1, 0), (3, 1, 1, 1)";
            ExecuteSqlCommand(sql);
        }

    }
}
