using System;
using System.Collections.Generic;
using CollegeManagementPeck.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementPeck.Data;

public partial class CollegeContext : DbContext
{
    public CollegeContext(DbContextOptions<CollegeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(e => e.CourseId)
                .ValueGeneratedNever()
                .HasColumnType("INT IDENTITY(1,1)");
            entity.Property(e => e.CourseName).HasColumnType("VARCHAR(100)");
            entity.Property(e => e.Credits).HasColumnType("INT");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.Property(e => e.EnrollmentId)
                .ValueGeneratedNever()
                .HasColumnType("INT IDENTITY(1,1)");
            entity.Property(e => e.CourseId).HasColumnType("INT");
            entity.Property(e => e.Grade).HasColumnType("VARCHAR(2)");
            entity.Property(e => e.StudentId).HasColumnType("INT");

            entity.HasOne(d => d.Course).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(e => e.StudentId)
                .ValueGeneratedNever()
                .HasColumnType("INT IDENTITY(1,1)");
            entity.Property(e => e.Email).HasColumnType("VARCHAR(100)");
            entity.Property(e => e.EnrollmentDate).HasColumnType("DATE");
            entity.Property(e => e.FirstName).HasColumnType("VARCHAR(50)");
            entity.Property(e => e.LastName).HasColumnType("VARCHAR(50)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
