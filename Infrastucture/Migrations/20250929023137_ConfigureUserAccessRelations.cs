using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureUserAccessRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PermisosModulos_Modulos_ModuloId",
                table: "PermisosModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Modulos_ModuloId",
                table: "Roles");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEmpresas_Empresas_EmpresaId",
                table: "UsersEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEmpresas_Users_UserId",
                table: "UsersEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersModulos_Modulos_ModuloId",
                table: "UsersModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersModulos_Users_UserId",
                table: "UsersModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersPermisos_PermisosModulos_PermisoModuloId",
                table: "UsersPermisos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersPermisos_Users_UserId",
                table: "UsersPermisos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersPermisos",
                table: "UsersPermisos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersModulos",
                table: "UsersModulos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersEmpresas",
                table: "UsersEmpresas");

            migrationBuilder.DropIndex(
                name: "IX_Roles_ModuloId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "ModuloId",
                table: "Roles");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "UsersPermisos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "UsersModulos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmpresaId1",
                table: "UsersEmpresas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "UsersEmpresas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Roles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Nivel",
                table: "Roles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "PermisosModulos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "PermisosModulos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Modulos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Modulos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersPermisos",
                table: "UsersPermisos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersModulos",
                table: "UsersModulos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersEmpresas",
                table: "UsersEmpresas",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UsersPermisos_UserId",
                table: "UsersPermisos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersPermisos_UserId1",
                table: "UsersPermisos",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_UsersModulos_UserId",
                table: "UsersModulos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersModulos_UserId1",
                table: "UsersModulos",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_UsersEmpresas_EmpresaId1",
                table: "UsersEmpresas",
                column: "EmpresaId1");

            migrationBuilder.CreateIndex(
                name: "IX_UsersEmpresas_UserId",
                table: "UsersEmpresas",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersEmpresas_UserId1",
                table: "UsersEmpresas",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_PermisosModulos_Modulos_ModuloId",
                table: "PermisosModulos",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEmpresas_Empresas_EmpresaId",
                table: "UsersEmpresas",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEmpresas_Empresas_EmpresaId1",
                table: "UsersEmpresas",
                column: "EmpresaId1",
                principalTable: "Empresas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEmpresas_Users_UserId",
                table: "UsersEmpresas",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEmpresas_Users_UserId1",
                table: "UsersEmpresas",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersModulos_Modulos_ModuloId",
                table: "UsersModulos",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersModulos_Users_UserId",
                table: "UsersModulos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersModulos_Users_UserId1",
                table: "UsersModulos",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersPermisos_PermisosModulos_PermisoModuloId",
                table: "UsersPermisos",
                column: "PermisoModuloId",
                principalTable: "PermisosModulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersPermisos_Users_UserId",
                table: "UsersPermisos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersPermisos_Users_UserId1",
                table: "UsersPermisos",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PermisosModulos_Modulos_ModuloId",
                table: "PermisosModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEmpresas_Empresas_EmpresaId",
                table: "UsersEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEmpresas_Empresas_EmpresaId1",
                table: "UsersEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEmpresas_Users_UserId",
                table: "UsersEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersEmpresas_Users_UserId1",
                table: "UsersEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersModulos_Modulos_ModuloId",
                table: "UsersModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersModulos_Users_UserId",
                table: "UsersModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersModulos_Users_UserId1",
                table: "UsersModulos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersPermisos_PermisosModulos_PermisoModuloId",
                table: "UsersPermisos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersPermisos_Users_UserId",
                table: "UsersPermisos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersPermisos_Users_UserId1",
                table: "UsersPermisos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersPermisos",
                table: "UsersPermisos");

            migrationBuilder.DropIndex(
                name: "IX_UsersPermisos_UserId",
                table: "UsersPermisos");

            migrationBuilder.DropIndex(
                name: "IX_UsersPermisos_UserId1",
                table: "UsersPermisos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersModulos",
                table: "UsersModulos");

            migrationBuilder.DropIndex(
                name: "IX_UsersModulos_UserId",
                table: "UsersModulos");

            migrationBuilder.DropIndex(
                name: "IX_UsersModulos_UserId1",
                table: "UsersModulos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersEmpresas",
                table: "UsersEmpresas");

            migrationBuilder.DropIndex(
                name: "IX_UsersEmpresas_EmpresaId1",
                table: "UsersEmpresas");

            migrationBuilder.DropIndex(
                name: "IX_UsersEmpresas_UserId",
                table: "UsersEmpresas");

            migrationBuilder.DropIndex(
                name: "IX_UsersEmpresas_UserId1",
                table: "UsersEmpresas");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "UsersPermisos");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "UsersModulos");

            migrationBuilder.DropColumn(
                name: "EmpresaId1",
                table: "UsersEmpresas");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "UsersEmpresas");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "Nivel",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "PermisosModulos");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Modulos");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<Guid>(
                name: "ModuloId",
                table: "Roles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "PermisosModulos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Modulos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersPermisos",
                table: "UsersPermisos",
                columns: new[] { "UserId", "PermisoModuloId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersModulos",
                table: "UsersModulos",
                columns: new[] { "UserId", "ModuloId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersEmpresas",
                table: "UsersEmpresas",
                columns: new[] { "UserId", "EmpresaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Roles_ModuloId",
                table: "Roles",
                column: "ModuloId");

            migrationBuilder.AddForeignKey(
                name: "FK_PermisosModulos_Modulos_ModuloId",
                table: "PermisosModulos",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Modulos_ModuloId",
                table: "Roles",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEmpresas_Empresas_EmpresaId",
                table: "UsersEmpresas",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersEmpresas_Users_UserId",
                table: "UsersEmpresas",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersModulos_Modulos_ModuloId",
                table: "UsersModulos",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersModulos_Users_UserId",
                table: "UsersModulos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersPermisos_PermisosModulos_PermisoModuloId",
                table: "UsersPermisos",
                column: "PermisoModuloId",
                principalTable: "PermisosModulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersPermisos_Users_UserId",
                table: "UsersPermisos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
