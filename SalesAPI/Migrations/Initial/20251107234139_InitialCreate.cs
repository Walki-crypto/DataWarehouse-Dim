using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesAPI.Migrations.Initial
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
                // This migration is intentionally empty because the database schema
                // already exists (created by EnsureCreated or previous deployments).
                // We keep an empty migration so EF Core can track the current
                // schema state without attempting to recreate objects.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
                // No-op: don't drop existing tables when reverting this initial
                // baseline migration because they were not created by EF migrations
                // in this state.
        }
    }
}
