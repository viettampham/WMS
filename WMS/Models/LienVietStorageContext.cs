using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WMS.Models;

public partial class LienVietStorageContext : DbContext
{
    public LienVietStorageContext(DbContextOptions<LienVietStorageContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AggregatedCounter> AggregatedCounters { get; set; }

    public virtual DbSet<AttendanceLog> AttendanceLogs { get; set; }

    public virtual DbSet<Audit> Audits { get; set; }

    public virtual DbSet<AuditDetail> AuditDetails { get; set; }

    public virtual DbSet<AutoCreateLunch> AutoCreateLunches { get; set; }

    public virtual DbSet<CheckInOut> CheckInOuts { get; set; }

    public virtual DbSet<Cont> Conts { get; set; }

    public virtual DbSet<ContImage> ContImages { get; set; }

    public virtual DbSet<Counter> Counters { get; set; }

    public virtual DbSet<CtpatCriterion> CtpatCriteria { get; set; }

    public virtual DbSet<CtpatTopic> CtpatTopics { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DetechIssue> DetechIssues { get; set; }

    public virtual DbSet<DocumentCtpat> DocumentCtpats { get; set; }

    public virtual DbSet<Hash> Hashes { get; set; }

    public virtual DbSet<HisSyncAttendanceLog> HisSyncAttendanceLogs { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<JobParameter> JobParameters { get; set; }

    public virtual DbSet<JobQueue> JobQueues { get; set; }

    public virtual DbSet<LeaveRequest> LeaveRequests { get; set; }

    public virtual DbSet<LeaveType> LeaveTypes { get; set; }

    public virtual DbSet<List> Lists { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<LogApprove> LogApproves { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OperationStandard> OperationStandards { get; set; }

    public virtual DbSet<PathConfig> PathConfigs { get; set; }

    public virtual DbSet<RegisForLunch> RegisForLunches { get; set; }

    public virtual DbSet<RegisForLunchDetail> RegisForLunchDetails { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Schema> Schemas { get; set; }

    public virtual DbSet<Server> Servers { get; set; }

    public virtual DbSet<Set> Sets { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserInfoWiseEye> UserInfoWiseEyes { get; set; }

    public virtual DbSet<WorkShift> WorkShifts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AggregatedCounter>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("PK_HangFire_CounterAggregated");

            entity.ToTable("AggregatedCounter", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_AggregatedCounter_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<AttendanceLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Attendan__3214EC27F418260B");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AttendanceStatus).HasMaxLength(50);
            entity.Property(e => e.CheckTime).HasPrecision(0);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.EnrollNumber).HasMaxLength(10);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.MachineIp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MachineIP");
            entity.Property(e => e.MachineNumber).HasDefaultValue(1);
            entity.Property(e => e.WorkShift).HasMaxLength(20);
        });

        modelBuilder.Entity<Audit>(entity =>
        {
            entity.ToTable("Audit");

            entity.Property(e => e.Auditor).HasMaxLength(50);
            entity.Property(e => e.DateCreate).HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Note).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<AuditDetail>(entity =>
        {
            entity.ToTable("AuditDetail");

            entity.Property(e => e.Assignee).HasMaxLength(50);
            entity.Property(e => e.DateCreate).HasColumnType("datetime");
            entity.Property(e => e.DetechIssue).HasMaxLength(300);
            entity.Property(e => e.DoneTime).HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.Evalue).HasMaxLength(10);
            entity.Property(e => e.ImageAfter).HasMaxLength(300);
            entity.Property(e => e.ImageBefore).HasMaxLength(300);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(300);
            entity.Property(e => e.OperationStandard).HasMaxLength(300);
            entity.Property(e => e.Owner).HasMaxLength(50);
            entity.Property(e => e.PlanAction).HasMaxLength(300);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<AutoCreateLunch>(entity =>
        {
            entity.ToTable("AutoCreateLunch");

            entity.Property(e => e.CreateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CheckInOut>(entity =>
        {
            entity.HasKey(e => e.TimeStr).HasName("PK_CheckInOut_1");

            entity.ToTable("CheckInOut");

            entity.Property(e => e.TimeStr).HasColumnType("datetime");
            entity.Property(e => e.NewType).HasMaxLength(50);
            entity.Property(e => e.OriginType).HasMaxLength(10);
            entity.Property(e => e.Source).HasMaxLength(50);
            entity.Property(e => e.TimeDate).HasColumnType("datetime");
            entity.Property(e => e.UserFullCode).HasMaxLength(10);
            entity.Property(e => e.UserFullName).HasMaxLength(50);
        });

        modelBuilder.Entity<Cont>(entity =>
        {
            entity.ToTable("Cont");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.NguoiKhaiBao).HasMaxLength(50);
            entity.Property(e => e.SoBooking).HasMaxLength(50);
            entity.Property(e => e.SoCont).HasMaxLength(50);
        });

        modelBuilder.Entity<ContImage>(entity =>
        {
            entity.ToTable("Cont_Image");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Idcont).HasColumnName("IDCont");
            entity.Property(e => e.NguoiChup).HasMaxLength(50);
            entity.Property(e => e.Path).HasMaxLength(200);
            entity.Property(e => e.ThoiGianChup).HasColumnType("datetime");
        });

        modelBuilder.Entity<Counter>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_Counter");

            entity.ToTable("Counter", "HangFire");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<CtpatCriterion>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Criteria).HasMaxLength(300);
            entity.Property(e => e.Idtopic).HasColumnName("IDTopic");
            entity.Property(e => e.Note).HasMaxLength(300);
        });

        modelBuilder.Entity<CtpatTopic>(entity =>
        {
            entity.ToTable("CtpatTopic");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Note).HasMaxLength(100);
            entity.Property(e => e.TakeOn).HasMaxLength(20);
            entity.Property(e => e.Topic).HasMaxLength(300);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.Property(e => e.DepartmentName).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(100);
        });

        modelBuilder.Entity<DetechIssue>(entity =>
        {
            entity.ToTable("DetechIssue");

            entity.Property(e => e.CodeIssue).HasMaxLength(10);
            entity.Property(e => e.DetechIssue1)
                .HasMaxLength(300)
                .HasColumnName("DetechIssue");
            entity.Property(e => e.Type).HasMaxLength(10);
        });

        modelBuilder.Entity<DocumentCtpat>(entity =>
        {
            entity.ToTable("DocumentCtpat");

            entity.Property(e => e.AddedBy).HasMaxLength(10);
            entity.Property(e => e.DateAdded).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.DocumentTitle).HasMaxLength(200);
            entity.Property(e => e.Note).HasMaxLength(200);
            entity.Property(e => e.PathDocument).HasMaxLength(100);
        });

        modelBuilder.Entity<Hash>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Field }).HasName("PK_HangFire_Hash");

            entity.ToTable("Hash", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Hash_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Field).HasMaxLength(100);
        });

        modelBuilder.Entity<HisSyncAttendanceLog>(entity =>
        {
            entity.Property(e => e.DateSync).HasColumnType("datetime");
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Job");

            entity.ToTable("Job", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Job_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => e.StateName, "IX_HangFire_Job_StateName").HasFilter("([StateName] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
            entity.Property(e => e.StateName).HasMaxLength(20);
        });

        modelBuilder.Entity<JobParameter>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Name }).HasName("PK_HangFire_JobParameter");

            entity.ToTable("JobParameter", "HangFire");

            entity.Property(e => e.Name).HasMaxLength(40);

            entity.HasOne(d => d.Job).WithMany(p => p.JobParameters)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_JobParameter_Job");
        });

        modelBuilder.Entity<JobQueue>(entity =>
        {
            entity.HasKey(e => new { e.Queue, e.Id }).HasName("PK_HangFire_JobQueue");

            entity.ToTable("JobQueue", "HangFire");

            entity.Property(e => e.Queue).HasMaxLength(50);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.FetchedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.ToTable("LeaveRequest");

            entity.Property(e => e.Assignee).HasMaxLength(50);
            entity.Property(e => e.AssigneeCode).HasMaxLength(10);
            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DayLeaves).HasMaxLength(100);
            entity.Property(e => e.FromDate).HasColumnType("datetime");
            entity.Property(e => e.Fullname).HasMaxLength(50);
            entity.Property(e => e.LeaveType).HasMaxLength(50);
            entity.Property(e => e.Message).HasMaxLength(100);
            entity.Property(e => e.MessageNotice).HasMaxLength(100);
            entity.Property(e => e.PendingAsigneeCode).HasMaxLength(10);
            entity.Property(e => e.PendingAsigneeName).HasMaxLength(50);
            entity.Property(e => e.Reason).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.ToDate).HasColumnType("datetime");
            entity.Property(e => e.TypeShift).HasMaxLength(50);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCode).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.ToTable("LeaveType");

            entity.Property(e => e.LeaveType1)
                .HasMaxLength(50)
                .HasColumnName("LeaveType");
            entity.Property(e => e.Note)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_List");

            entity.ToTable("List", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_List_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("Location");

            entity.Property(e => e.Location1)
                .HasMaxLength(50)
                .HasColumnName("Location");
            entity.Property(e => e.Note).HasMaxLength(300);
        });

        modelBuilder.Entity<LogApprove>(entity =>
        {
            entity.ToTable("Log_Approve");

            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.ActionTime).HasColumnType("datetime");
            entity.Property(e => e.ApproverCode).HasMaxLength(10);
            entity.Property(e => e.ApproverName).HasMaxLength(50);
            entity.Property(e => e.Comment).HasMaxLength(100);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.Property(e => e.MenuName).HasMaxLength(50);
            entity.Property(e => e.MessageText).HasMaxLength(300);
            entity.Property(e => e.PendingCode).HasMaxLength(10);
            entity.Property(e => e.SenderCode).HasMaxLength(10);
            entity.Property(e => e.SenderName).HasMaxLength(50);
            entity.Property(e => e.TimeNotice).HasColumnType("datetime");
        });

        modelBuilder.Entity<OperationStandard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangMuc");

            entity.ToTable("OperationStandard");

            entity.Property(e => e.Note).HasMaxLength(300);
            entity.Property(e => e.OperationStandard1)
                .HasMaxLength(300)
                .HasColumnName("OperationStandard");
        });

        modelBuilder.Entity<PathConfig>(entity =>
        {
            entity.ToTable("Path_Config");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.PathLocation).HasMaxLength(300);
            entity.Property(e => e.PathName).HasMaxLength(50);
        });

        modelBuilder.Entity<RegisForLunch>(entity =>
        {
            entity.ToTable("RegisForLunch");

            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<RegisForLunchDetail>(entity =>
        {
            entity.ToTable("RegisForLunchDetail");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.ImportBy)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ImportDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(50);
            entity.Property(e => e.Reason).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleLevel).HasName("PK_Role_1");

            entity.ToTable("Role");

            entity.Property(e => e.RoleLevel).ValueGeneratedNever();
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Note).HasMaxLength(100);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Schema>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("PK_HangFire_Schema");

            entity.ToTable("Schema", "HangFire");

            entity.Property(e => e.Version).ValueGeneratedNever();
        });

        modelBuilder.Entity<Server>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Server");

            entity.ToTable("Server", "HangFire");

            entity.HasIndex(e => e.LastHeartbeat, "IX_HangFire_Server_LastHeartbeat");

            entity.Property(e => e.Id).HasMaxLength(200);
            entity.Property(e => e.LastHeartbeat).HasColumnType("datetime");
        });

        modelBuilder.Entity<Set>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Value }).HasName("PK_HangFire_Set");

            entity.ToTable("Set", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Set_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => new { e.Key, e.Score }, "IX_HangFire_Set_Score");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(256);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Id }).HasName("PK_HangFire_State");

            entity.ToTable("State", "HangFire");

            entity.HasIndex(e => e.CreatedAt, "IX_HangFire_State_CreatedAt");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(20);
            entity.Property(e => e.Reason).HasMaxLength(100);

            entity.HasOne(d => d.Job).WithMany(p => p.States)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_State_Job");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Avatar).HasMaxLength(500);
            entity.Property(e => e.Cccd)
                .HasMaxLength(50)
                .HasColumnName("CCCD");
            entity.Property(e => e.CccdAddress).HasMaxLength(100);
            entity.Property(e => e.CodeUser).HasMaxLength(10);
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.DeleteAt).HasColumnType("datetime");
            entity.Property(e => e.DeleteBy).HasMaxLength(50);
            entity.Property(e => e.DirectManagerCode).HasMaxLength(10);
            entity.Property(e => e.DirectManagerName).HasMaxLength(50);
            entity.Property(e => e.EditAt).HasColumnType("datetime");
            entity.Property(e => e.EditBy).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LastLoginAt).HasColumnType("datetime");
            entity.Property(e => e.LockedUntil).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PhongBan).HasMaxLength(50);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(50);

            entity.HasOne(d => d.RoleLevelNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleLevel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Role");
        });

        modelBuilder.Entity<UserInfoWiseEye>(entity =>
        {
            entity.HasKey(e => e.UserEnrollNumber);

            entity.ToTable("UserInfoWiseEye");

            entity.Property(e => e.UserEnrollNumber).ValueGeneratedNever();
            entity.Property(e => e.UserCardNo).HasMaxLength(20);
            entity.Property(e => e.UserFullCode).HasMaxLength(10);
            entity.Property(e => e.UserFullName).HasMaxLength(50);
        });

        modelBuilder.Entity<WorkShift>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__WorkShif__3214EC07087BD0DD");

            entity.HasIndex(e => e.ShiftCode, "UQ__WorkShif__9377D56258A7D144").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.EndCheckIn).HasPrecision(0);
            entity.Property(e => e.EndCheckOut).HasPrecision(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ShiftName).HasMaxLength(100);
            entity.Property(e => e.StartCheckIn).HasPrecision(0);
            entity.Property(e => e.StartCheckOut).HasPrecision(0);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
