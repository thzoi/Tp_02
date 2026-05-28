using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Professor> Professores => Set<Professor>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.ToTable("Pessoas");
            entity.UseTptMappingStrategy();
            entity.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Cpf).HasMaxLength(14).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Telefone).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Curso>(entity =>
        {
            entity.ToTable("Cursos");
            entity.HasIndex(x => x.Codigo).IsUnique();
            entity.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Nivel).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Turno).HasMaxLength(30).IsRequired();

        });

        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.ToTable("Alunos");
            entity.Property(x => x.Matricula).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Situacao).HasMaxLength(30).IsRequired();
            entity.Property(x => x.SemestreIngresso).HasMaxLength(10).IsRequired();
            entity.HasOne(x => x.Curso)
                .WithMany(x => x.Alunos)
                .HasForeignKey(x => x.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

        });

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.ToTable("Professores");
            entity.Property(x => x.Siape).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Area).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Titulacao).HasMaxLength(80).IsRequired();
            entity.Property(x => x.RegimeTrabalho).HasMaxLength(40).IsRequired();

        });

        modelBuilder.Entity<Disciplina>(entity =>
        {
            entity.ToTable("Disciplinas");
            entity.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Periodo).HasMaxLength(30).IsRequired();
            entity.HasOne(x => x.Curso)
                .WithMany(x => x.Disciplinas)
                .HasForeignKey(x => x.CursoId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Professor)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);

        });

        modelBuilder.Entity<Turma>(entity =>
        {
            entity.ToTable("Turmas");
            entity.HasIndex(x => x.Codigo).IsUnique();
            entity.Property(x => x.Codigo).HasMaxLength(30).IsRequired();
            entity.Property(x => x.AnoLetivo).HasMaxLength(4).IsRequired();
            entity.Property(x => x.Semestre).HasMaxLength(10).IsRequired();
            entity.HasOne(x => x.Disciplina)
                .WithMany(x => x.Turmas)
                .HasForeignKey(x => x.DisciplinaId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Professor)
                .WithMany()
                .HasForeignKey(x => x.ProfessorId)
                .OnDelete(DeleteBehavior.SetNull);

        });

        modelBuilder.Entity<Matricula>(entity =>
        {
            entity.ToTable("Matriculas");
            entity.HasIndex(x => new { x.AlunoId, x.TurmaId }).IsUnique();
            entity.Property(x => x.Situacao).HasMaxLength(30).IsRequired();
            entity.Property(x => x.NotaFinal).HasPrecision(5, 2);
            entity.HasOne(x => x.Aluno)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.AlunoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Turma)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.TurmaId)
                .OnDelete(DeleteBehavior.Cascade);

        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(160).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Perfil).HasMaxLength(30).IsRequired();

        });
    }
}
