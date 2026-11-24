using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GGPwr.Api.Migrations
{
    /// <inheritdoc />
    public partial class ExchangesAndPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassGroups_Courses_CourseId",
                table: "ClassGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_ClassGroups_ClassGroupId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Users_UserId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Exchanges_ClassGroups_ResponderGroupId",
                table: "Exchanges");

            migrationBuilder.DropForeignKey(
                name: "FK_Exchanges_Posts_PostId",
                table: "Exchanges");

            migrationBuilder.DropForeignKey(
                name: "FK_Exchanges_Users_ResponderId",
                table: "Exchanges");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Posts_PostId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Users_ReceiverId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Users_SenderId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Posts_ClassGroups_OfferedGroupId",
                table: "Posts");

            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Users_AuthorId",
                table: "Posts");

            migrationBuilder.DropForeignKey(
                name: "FK_PostTargetGroups_ClassGroups_ClassGroupId",
                table: "PostTargetGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_PostTargetGroups_Posts_PostId",
                table: "PostTargetGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Posts",
                table: "Posts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Messages",
                table: "Messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Exchanges",
                table: "Exchanges");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PostTargetGroups",
                table: "PostTargetGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClassGroups",
                table: "ClassGroups");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Posts",
                newName: "posts");

            migrationBuilder.RenameTable(
                name: "Messages",
                newName: "messages");

            migrationBuilder.RenameTable(
                name: "Exchanges",
                newName: "exchanges");

            migrationBuilder.RenameTable(
                name: "Enrollments",
                newName: "enrollments");

            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "courses");

            migrationBuilder.RenameTable(
                name: "PostTargetGroups",
                newName: "post_target_groups");

            migrationBuilder.RenameTable(
                name: "ClassGroups",
                newName: "class_groups");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "users",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "users",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "users",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "StudentNumber",
                table: "users",
                newName: "student_number");

            migrationBuilder.RenameColumn(
                name: "PasswordResetTokenHash",
                table: "users",
                newName: "password_reset_token_hash");

            migrationBuilder.RenameColumn(
                name: "PasswordResetExpiresAt",
                table: "users",
                newName: "password_reset_expires_at");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "users",
                newName: "password_hash");

            migrationBuilder.RenameColumn(
                name: "MfaSecret",
                table: "users",
                newName: "mfa_secret");

            migrationBuilder.RenameColumn(
                name: "LockedUntil",
                table: "users",
                newName: "locked_until");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "users",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "users",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "GoogleId",
                table: "users",
                newName: "google_id");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "users",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "FailedLoginCount",
                table: "users",
                newName: "failed_login_count");

            migrationBuilder.RenameColumn(
                name: "EmailVerifiedAt",
                table: "users",
                newName: "email_verified_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "users",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Users_Email",
                table: "users",
                newName: "ix_users_email");

            migrationBuilder.RenameIndex(
                name: "IX_Users_StudentNumber",
                table: "users",
                newName: "ix_users_student_number");

            migrationBuilder.RenameIndex(
                name: "IX_Users_PasswordResetTokenHash",
                table: "users",
                newName: "ix_users_password_reset_token_hash");

            migrationBuilder.RenameIndex(
                name: "IX_Users_GoogleId",
                table: "users",
                newName: "ix_users_google_id");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "posts",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "posts",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "posts",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "posts",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "OfferedGroupId",
                table: "posts",
                newName: "offered_group_id");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "posts",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "ExpiresAt",
                table: "posts",
                newName: "expires_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "posts",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "AuthorId",
                table: "posts",
                newName: "author_id");

            migrationBuilder.RenameIndex(
                name: "IX_Posts_Status_ExpiresAt",
                table: "posts",
                newName: "ix_posts_status_expires_at");

            migrationBuilder.RenameIndex(
                name: "IX_Posts_OfferedGroupId",
                table: "posts",
                newName: "ix_posts_offered_group_id");

            migrationBuilder.RenameIndex(
                name: "IX_Posts_AuthorId_OfferedGroupId",
                table: "posts",
                newName: "ix_posts_author_id_offered_group_id");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "messages",
                newName: "content");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "messages",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SenderId",
                table: "messages",
                newName: "sender_id");

            migrationBuilder.RenameColumn(
                name: "ReceiverId",
                table: "messages",
                newName: "receiver_id");

            migrationBuilder.RenameColumn(
                name: "ReadAt",
                table: "messages",
                newName: "read_at");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "messages",
                newName: "post_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "messages",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_SenderId",
                table: "messages",
                newName: "ix_messages_sender_id");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_ReceiverId_ReadAt",
                table: "messages",
                newName: "ix_messages_receiver_id_read_at");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_PostId_CreatedAt",
                table: "messages",
                newName: "ix_messages_post_id_created_at");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "exchanges",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "exchanges",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "exchanges",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "ResponderId",
                table: "exchanges",
                newName: "responder_id");

            migrationBuilder.RenameColumn(
                name: "ResponderGroupId",
                table: "exchanges",
                newName: "responder_group_id");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "exchanges",
                newName: "post_id");

            migrationBuilder.RenameColumn(
                name: "DecisionDeadline",
                table: "exchanges",
                newName: "decision_deadline");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "exchanges",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "CompletedAt",
                table: "exchanges",
                newName: "completed_at");

            migrationBuilder.RenameColumn(
                name: "AcceptedAt",
                table: "exchanges",
                newName: "accepted_at");

            migrationBuilder.RenameIndex(
                name: "IX_Exchanges_ResponderId",
                table: "exchanges",
                newName: "ix_exchanges_responder_id");

            migrationBuilder.RenameIndex(
                name: "IX_Exchanges_ResponderGroupId",
                table: "exchanges",
                newName: "ix_exchanges_responder_group_id");

            migrationBuilder.RenameIndex(
                name: "IX_Exchanges_PostId",
                table: "exchanges",
                newName: "ix_exchanges_post_id");

            migrationBuilder.RenameColumn(
                name: "Source",
                table: "enrollments",
                newName: "source");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "enrollments",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "enrollments",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "enrollments",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "enrollments",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "ClassGroupId",
                table: "enrollments",
                newName: "class_group_id");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_UserId_ClassGroupId",
                table: "enrollments",
                newName: "ix_enrollments_user_id_class_group_id");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_ClassGroupId",
                table: "enrollments",
                newName: "ix_enrollments_class_group_id");

            migrationBuilder.RenameColumn(
                name: "Term",
                table: "courses",
                newName: "term");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "courses",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Faculty",
                table: "courses",
                newName: "faculty");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "courses",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "courses",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "courses",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "courses",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "courses",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_Code_Term",
                table: "courses",
                newName: "ix_courses_code_term");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "post_target_groups",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "ClassGroupId",
                table: "post_target_groups",
                newName: "class_group_id");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "post_target_groups",
                newName: "post_id");

            migrationBuilder.RenameIndex(
                name: "IX_PostTargetGroups_ClassGroupId",
                table: "post_target_groups",
                newName: "ix_post_target_groups_class_group_id");

            migrationBuilder.RenameColumn(
                name: "Room",
                table: "class_groups",
                newName: "room");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "class_groups",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "WeekParity",
                table: "class_groups",
                newName: "week_parity");

            migrationBuilder.RenameColumn(
                name: "UsosUnitId",
                table: "class_groups",
                newName: "usos_unit_id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "class_groups",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "class_groups",
                newName: "start_time");

            migrationBuilder.RenameColumn(
                name: "LecturerName",
                table: "class_groups",
                newName: "lecturer_name");

            migrationBuilder.RenameColumn(
                name: "LecturerEmail",
                table: "class_groups",
                newName: "lecturer_email");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "class_groups",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "GroupNumber",
                table: "class_groups",
                newName: "group_number");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "class_groups",
                newName: "end_time");

            migrationBuilder.RenameColumn(
                name: "DayOfWeek",
                table: "class_groups",
                newName: "day_of_week");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "class_groups",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "class_groups",
                newName: "course_id");

            migrationBuilder.RenameColumn(
                name: "ClassType",
                table: "class_groups",
                newName: "class_type");

            migrationBuilder.RenameIndex(
                name: "IX_ClassGroups_CourseId_ClassType_GroupNumber",
                table: "class_groups",
                newName: "ix_class_groups_course_id_class_type_group_number");

            migrationBuilder.AddPrimaryKey(
                name: "pk_users",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_posts",
                table: "posts",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_messages",
                table: "messages",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_exchanges",
                table: "exchanges",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_enrollments",
                table: "enrollments",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_courses",
                table: "courses",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_post_target_groups",
                table: "post_target_groups",
                columns: new[] { "post_id", "class_group_id" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_class_groups",
                table: "class_groups",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_class_groups_courses_course_id",
                table: "class_groups",
                column: "course_id",
                principalTable: "courses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_enrollments_class_groups_class_group_id",
                table: "enrollments",
                column: "class_group_id",
                principalTable: "class_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_enrollments_users_user_id",
                table: "enrollments",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_exchanges_class_groups_responder_group_id",
                table: "exchanges",
                column: "responder_group_id",
                principalTable: "class_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_exchanges_posts_post_id",
                table: "exchanges",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_exchanges_users_responder_id",
                table: "exchanges",
                column: "responder_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_messages_posts_post_id",
                table: "messages",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_messages_users_receiver_id",
                table: "messages",
                column: "receiver_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_messages_users_sender_id",
                table: "messages",
                column: "sender_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_target_groups_class_groups_class_group_id",
                table: "post_target_groups",
                column: "class_group_id",
                principalTable: "class_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_post_target_groups_posts_post_id",
                table: "post_target_groups",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_posts_class_groups_offered_group_id",
                table: "posts",
                column: "offered_group_id",
                principalTable: "class_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_posts_users_author_id",
                table: "posts",
                column: "author_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_class_groups_courses_course_id",
                table: "class_groups");

            migrationBuilder.DropForeignKey(
                name: "fk_enrollments_class_groups_class_group_id",
                table: "enrollments");

            migrationBuilder.DropForeignKey(
                name: "fk_enrollments_users_user_id",
                table: "enrollments");

            migrationBuilder.DropForeignKey(
                name: "fk_exchanges_class_groups_responder_group_id",
                table: "exchanges");

            migrationBuilder.DropForeignKey(
                name: "fk_exchanges_posts_post_id",
                table: "exchanges");

            migrationBuilder.DropForeignKey(
                name: "fk_exchanges_users_responder_id",
                table: "exchanges");

            migrationBuilder.DropForeignKey(
                name: "fk_messages_posts_post_id",
                table: "messages");

            migrationBuilder.DropForeignKey(
                name: "fk_messages_users_receiver_id",
                table: "messages");

            migrationBuilder.DropForeignKey(
                name: "fk_messages_users_sender_id",
                table: "messages");

            migrationBuilder.DropForeignKey(
                name: "fk_post_target_groups_class_groups_class_group_id",
                table: "post_target_groups");

            migrationBuilder.DropForeignKey(
                name: "fk_post_target_groups_posts_post_id",
                table: "post_target_groups");

            migrationBuilder.DropForeignKey(
                name: "fk_posts_class_groups_offered_group_id",
                table: "posts");

            migrationBuilder.DropForeignKey(
                name: "fk_posts_users_author_id",
                table: "posts");

            migrationBuilder.DropPrimaryKey(
                name: "pk_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "pk_posts",
                table: "posts");

            migrationBuilder.DropPrimaryKey(
                name: "pk_messages",
                table: "messages");

            migrationBuilder.DropPrimaryKey(
                name: "pk_exchanges",
                table: "exchanges");

            migrationBuilder.DropPrimaryKey(
                name: "pk_enrollments",
                table: "enrollments");

            migrationBuilder.DropPrimaryKey(
                name: "pk_courses",
                table: "courses");

            migrationBuilder.DropPrimaryKey(
                name: "pk_post_target_groups",
                table: "post_target_groups");

            migrationBuilder.DropPrimaryKey(
                name: "pk_class_groups",
                table: "class_groups");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "posts",
                newName: "Posts");

            migrationBuilder.RenameTable(
                name: "messages",
                newName: "Messages");

            migrationBuilder.RenameTable(
                name: "exchanges",
                newName: "Exchanges");

            migrationBuilder.RenameTable(
                name: "enrollments",
                newName: "Enrollments");

            migrationBuilder.RenameTable(
                name: "courses",
                newName: "Courses");

            migrationBuilder.RenameTable(
                name: "post_target_groups",
                newName: "PostTargetGroups");

            migrationBuilder.RenameTable(
                name: "class_groups",
                newName: "ClassGroups");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "Users",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Users",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Users",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "student_number",
                table: "Users",
                newName: "StudentNumber");

            migrationBuilder.RenameColumn(
                name: "password_reset_token_hash",
                table: "Users",
                newName: "PasswordResetTokenHash");

            migrationBuilder.RenameColumn(
                name: "password_reset_expires_at",
                table: "Users",
                newName: "PasswordResetExpiresAt");

            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "mfa_secret",
                table: "Users",
                newName: "MfaSecret");

            migrationBuilder.RenameColumn(
                name: "locked_until",
                table: "Users",
                newName: "LockedUntil");

            migrationBuilder.RenameColumn(
                name: "last_name",
                table: "Users",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "Users",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "google_id",
                table: "Users",
                newName: "GoogleId");

            migrationBuilder.RenameColumn(
                name: "first_name",
                table: "Users",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "failed_login_count",
                table: "Users",
                newName: "FailedLoginCount");

            migrationBuilder.RenameColumn(
                name: "email_verified_at",
                table: "Users",
                newName: "EmailVerifiedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Users",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_users_email",
                table: "Users",
                newName: "IX_Users_Email");

            migrationBuilder.RenameIndex(
                name: "ix_users_student_number",
                table: "Users",
                newName: "IX_Users_StudentNumber");

            migrationBuilder.RenameIndex(
                name: "ix_users_password_reset_token_hash",
                table: "Users",
                newName: "IX_Users_PasswordResetTokenHash");

            migrationBuilder.RenameIndex(
                name: "ix_users_google_id",
                table: "Users",
                newName: "IX_Users_GoogleId");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Posts",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Posts",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Posts",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Posts",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "offered_group_id",
                table: "Posts",
                newName: "OfferedGroupId");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "Posts",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "expires_at",
                table: "Posts",
                newName: "ExpiresAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Posts",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "author_id",
                table: "Posts",
                newName: "AuthorId");

            migrationBuilder.RenameIndex(
                name: "ix_posts_status_expires_at",
                table: "Posts",
                newName: "IX_Posts_Status_ExpiresAt");

            migrationBuilder.RenameIndex(
                name: "ix_posts_offered_group_id",
                table: "Posts",
                newName: "IX_Posts_OfferedGroupId");

            migrationBuilder.RenameIndex(
                name: "ix_posts_author_id_offered_group_id",
                table: "Posts",
                newName: "IX_Posts_AuthorId_OfferedGroupId");

            migrationBuilder.RenameColumn(
                name: "content",
                table: "Messages",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Messages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "sender_id",
                table: "Messages",
                newName: "SenderId");

            migrationBuilder.RenameColumn(
                name: "receiver_id",
                table: "Messages",
                newName: "ReceiverId");

            migrationBuilder.RenameColumn(
                name: "read_at",
                table: "Messages",
                newName: "ReadAt");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "Messages",
                newName: "PostId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Messages",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_messages_sender_id",
                table: "Messages",
                newName: "IX_Messages_SenderId");

            migrationBuilder.RenameIndex(
                name: "ix_messages_receiver_id_read_at",
                table: "Messages",
                newName: "IX_Messages_ReceiverId_ReadAt");

            migrationBuilder.RenameIndex(
                name: "ix_messages_post_id_created_at",
                table: "Messages",
                newName: "IX_Messages_PostId_CreatedAt");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Exchanges",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Exchanges",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Exchanges",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "responder_id",
                table: "Exchanges",
                newName: "ResponderId");

            migrationBuilder.RenameColumn(
                name: "responder_group_id",
                table: "Exchanges",
                newName: "ResponderGroupId");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "Exchanges",
                newName: "PostId");

            migrationBuilder.RenameColumn(
                name: "decision_deadline",
                table: "Exchanges",
                newName: "DecisionDeadline");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Exchanges",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "completed_at",
                table: "Exchanges",
                newName: "CompletedAt");

            migrationBuilder.RenameColumn(
                name: "accepted_at",
                table: "Exchanges",
                newName: "AcceptedAt");

            migrationBuilder.RenameIndex(
                name: "ix_exchanges_responder_id",
                table: "Exchanges",
                newName: "IX_Exchanges_ResponderId");

            migrationBuilder.RenameIndex(
                name: "ix_exchanges_responder_group_id",
                table: "Exchanges",
                newName: "IX_Exchanges_ResponderGroupId");

            migrationBuilder.RenameIndex(
                name: "ix_exchanges_post_id",
                table: "Exchanges",
                newName: "IX_Exchanges_PostId");

            migrationBuilder.RenameColumn(
                name: "source",
                table: "Enrollments",
                newName: "Source");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Enrollments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Enrollments",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Enrollments",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Enrollments",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "class_group_id",
                table: "Enrollments",
                newName: "ClassGroupId");

            migrationBuilder.RenameIndex(
                name: "ix_enrollments_user_id_class_group_id",
                table: "Enrollments",
                newName: "IX_Enrollments_UserId_ClassGroupId");

            migrationBuilder.RenameIndex(
                name: "ix_enrollments_class_group_id",
                table: "Enrollments",
                newName: "IX_Enrollments_ClassGroupId");

            migrationBuilder.RenameColumn(
                name: "term",
                table: "Courses",
                newName: "Term");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Courses",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "faculty",
                table: "Courses",
                newName: "Faculty");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "Courses",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Courses",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Courses",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "Courses",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Courses",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_courses_code_term",
                table: "Courses",
                newName: "IX_Courses_Code_Term");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "PostTargetGroups",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "class_group_id",
                table: "PostTargetGroups",
                newName: "ClassGroupId");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "PostTargetGroups",
                newName: "PostId");

            migrationBuilder.RenameIndex(
                name: "ix_post_target_groups_class_group_id",
                table: "PostTargetGroups",
                newName: "IX_PostTargetGroups_ClassGroupId");

            migrationBuilder.RenameColumn(
                name: "room",
                table: "ClassGroups",
                newName: "Room");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "ClassGroups",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "week_parity",
                table: "ClassGroups",
                newName: "WeekParity");

            migrationBuilder.RenameColumn(
                name: "usos_unit_id",
                table: "ClassGroups",
                newName: "UsosUnitId");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "ClassGroups",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "start_time",
                table: "ClassGroups",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "lecturer_name",
                table: "ClassGroups",
                newName: "LecturerName");

            migrationBuilder.RenameColumn(
                name: "lecturer_email",
                table: "ClassGroups",
                newName: "LecturerEmail");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "ClassGroups",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "group_number",
                table: "ClassGroups",
                newName: "GroupNumber");

            migrationBuilder.RenameColumn(
                name: "end_time",
                table: "ClassGroups",
                newName: "EndTime");

            migrationBuilder.RenameColumn(
                name: "day_of_week",
                table: "ClassGroups",
                newName: "DayOfWeek");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "ClassGroups",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "course_id",
                table: "ClassGroups",
                newName: "CourseId");

            migrationBuilder.RenameColumn(
                name: "class_type",
                table: "ClassGroups",
                newName: "ClassType");

            migrationBuilder.RenameIndex(
                name: "ix_class_groups_course_id_class_type_group_number",
                table: "ClassGroups",
                newName: "IX_ClassGroups_CourseId_ClassType_GroupNumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Posts",
                table: "Posts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Messages",
                table: "Messages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Exchanges",
                table: "Exchanges",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PostTargetGroups",
                table: "PostTargetGroups",
                columns: new[] { "PostId", "ClassGroupId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClassGroups",
                table: "ClassGroups",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassGroups_Courses_CourseId",
                table: "ClassGroups",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_ClassGroups_ClassGroupId",
                table: "Enrollments",
                column: "ClassGroupId",
                principalTable: "ClassGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Users_UserId",
                table: "Enrollments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Exchanges_ClassGroups_ResponderGroupId",
                table: "Exchanges",
                column: "ResponderGroupId",
                principalTable: "ClassGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Exchanges_Posts_PostId",
                table: "Exchanges",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Exchanges_Users_ResponderId",
                table: "Exchanges",
                column: "ResponderId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Posts_PostId",
                table: "Messages",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Users_ReceiverId",
                table: "Messages",
                column: "ReceiverId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Users_SenderId",
                table: "Messages",
                column: "SenderId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_ClassGroups_OfferedGroupId",
                table: "Posts",
                column: "OfferedGroupId",
                principalTable: "ClassGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Users_AuthorId",
                table: "Posts",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PostTargetGroups_ClassGroups_ClassGroupId",
                table: "PostTargetGroups",
                column: "ClassGroupId",
                principalTable: "ClassGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PostTargetGroups_Posts_PostId",
                table: "PostTargetGroups",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
