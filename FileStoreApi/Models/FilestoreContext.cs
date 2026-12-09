using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FileStoreApi.Models;

public partial class FilestoreContext : DbContext
{
    public FilestoreContext()
    {
    }

    public FilestoreContext(DbContextOptions<FilestoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("files");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasColumnType("text")
                .HasColumnName("contentType");
            entity.Property(e => e.FileData).HasColumnName("fileData");
            entity.Property(e => e.FileName)
                .HasColumnType("text")
                .HasColumnName("fileName");
            entity.Property(e => e.RegTime)
                .HasColumnType("datetime")
                .HasColumnName("regTime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
