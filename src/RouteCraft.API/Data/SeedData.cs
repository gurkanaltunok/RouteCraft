using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure.Persistence;
using System.Linq;

namespace RouteCraft.API.Data;

public static class SeedData
{
    public static async Task SeedAdminUser(UserManager<AppUser> userManager, RoleManager<Role> roleManager)
    {
        // Check if admin user exists
        var adminEmail = "admin@routecraft.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new AppUser
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true,
                IsActive = true
            };

            // Password: Admin123! (meets requirements: 8+ characters, uppercase/lowercase, number, special character)
            // Note: 123456 doesn't meet password requirements, so we use Admin123!
            var result = await userManager.CreateAsync(adminUser, "Admin123!");

            if (result.Succeeded)
            {
                // Ensure User role exists (RoleID = 1)
                var userRoleExists = await roleManager.RoleExistsAsync("User");
                if (!userRoleExists)
                {
                    var userRole = new Role { Name = "User", RoleID = 1 };
                    // Set Id manually to ensure consistency
                    userRole.Id = "1";
                    userRole.NormalizedName = "USER";
                    var userRoleResult = await roleManager.CreateAsync(userRole);
                    if (userRoleResult.Succeeded)
                    {
                        Console.WriteLine("User role created with RoleID=1!");
                    }
                }
                else
                {
                    // Update existing User role to ensure RoleID=1
                    var userRole = await roleManager.FindByNameAsync("User");
                    if (userRole != null && userRole.RoleID != 1)
                    {
                        userRole.RoleID = 1;
                        if (string.IsNullOrEmpty(userRole.Id))
                        {
                            userRole.Id = "1";
                        }
                        await roleManager.UpdateAsync(userRole);
                        Console.WriteLine("User role updated with RoleID=1!");
                    }
                }

                // Ensure Admin role exists (RoleID = 2)
                var roleExists = await roleManager.RoleExistsAsync("Admin");
                if (!roleExists)
                {
                    var adminRole = new Role { Name = "Admin", RoleID = 2 };
                    // Set Id manually to ensure consistency
                    adminRole.Id = "2";
                    adminRole.NormalizedName = "ADMIN";
                    await roleManager.CreateAsync(adminRole);
                    Console.WriteLine("Admin role created with RoleID=2!");
                }
                else
                {
                    // Update existing Admin role to ensure RoleID=2
                    var adminRole = await roleManager.FindByNameAsync("Admin");
                    if (adminRole != null && adminRole.RoleID != 2)
                    {
                        adminRole.RoleID = 2;
                        if (string.IsNullOrEmpty(adminRole.Id))
                        {
                            adminRole.Id = "2";
                        }
                        await roleManager.UpdateAsync(adminRole);
                        Console.WriteLine("Admin role updated with RoleID=2!");
                    }
                }
                
                // Add user to Admin role
                var adminRoles = await userManager.GetRolesAsync(adminUser);
                if (!adminRoles.Contains("Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine("Admin user added to Admin role!");
                }
                
                Console.WriteLine("Admin user created!");
                Console.WriteLine($"Email: {adminEmail}");
                Console.WriteLine($"Username: admin");
                Console.WriteLine($"Password: Admin123!");
            }
            else
            {
                Console.WriteLine("Error creating admin user:");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"- {error.Description}");
                }
            }
        }
        else
        {
            Console.WriteLine("Admin user already exists.");
            
            // Ensure User role exists (RoleID = 1)
            var userRoleExists = await roleManager.RoleExistsAsync("User");
            if (!userRoleExists)
            {
                var userRole = new Role { Name = "User", RoleID = 1 };
                userRole.Id = "1";
                userRole.NormalizedName = "USER";
                var userRoleResult = await roleManager.CreateAsync(userRole);
                if (userRoleResult.Succeeded)
                {
                    Console.WriteLine("User role created with RoleID=1!");
                }
            }
            else
            {
                // Update existing User role to ensure RoleID=1
                var userRole = await roleManager.FindByNameAsync("User");
                if (userRole != null && userRole.RoleID != 1)
                {
                    userRole.RoleID = 1;
                    if (string.IsNullOrEmpty(userRole.Id))
                    {
                        userRole.Id = "1";
                    }
                    await roleManager.UpdateAsync(userRole);
                    Console.WriteLine("User role updated with RoleID=1!");
                }
            }

            // Ensure Admin role exists (RoleID = 2)
            var roleExists = await roleManager.RoleExistsAsync("Admin");
            if (!roleExists)
            {
                var adminRole = new Role { Name = "Admin", RoleID = 2 };
                adminRole.Id = "2";
                adminRole.NormalizedName = "ADMIN";
                await roleManager.CreateAsync(adminRole);
                Console.WriteLine("Admin role created with RoleID=2!");
            }
            else
            {
                // Update existing Admin role to ensure RoleID=2
                var adminRole = await roleManager.FindByNameAsync("Admin");
                if (adminRole != null && adminRole.RoleID != 2)
                {
                    adminRole.RoleID = 2;
                    if (string.IsNullOrEmpty(adminRole.Id))
                    {
                        adminRole.Id = "2";
                    }
                    await roleManager.UpdateAsync(adminRole);
                    Console.WriteLine("Admin role updated with RoleID=2!");
                }
            }
            
            // Ensure admin user has Admin role
            var adminRoles = await userManager.GetRolesAsync(adminUser);
            if (!adminRoles.Contains("Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine("Admin user added to Admin role!");
            }
        }

        // Create anonymous user (for creating routes without logging in)
        var anonymousUser = await userManager.FindByNameAsync("anonymous");
        if (anonymousUser == null)
        {
            anonymousUser = new AppUser
            {
                UserName = "anonymous",
                Email = "anonymous@routecraft.com",
                EmailConfirmed = true,
                IsActive = true
            };

            // Random password for anonymous user (will not be used)
            var anonymousResult = await userManager.CreateAsync(anonymousUser, "Anonymous123!@#");
            if (anonymousResult.Succeeded)
            {
                Console.WriteLine("Anonymous user created!");
            }
        }

        // Ensure all existing users have verified emails (for development/testing purposes)
        var allUsers = userManager.Users.ToList();
        foreach (var user in allUsers)
        {
            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await userManager.UpdateAsync(user);
                Console.WriteLine($"Email verified for user: {user.Email}");
            }
        }
    }

    public static async Task SeedActivityTypes(ApplicationDbContext context)
    {
        var activityTypes = new[]
        {
            new { Name = "Hiking", Description = "Hiking and trekking activities" },
            new { Name = "Cycling", Description = "Cycling and biking activities" },
            new { Name = "Running", Description = "Running and jogging activities" },
            new { Name = "Camping", Description = "Camping and outdoor activities" },
            new { Name = "Photography", Description = "Photography and nature photography" },
            new { Name = "Bird Watching", Description = "Bird watching and wildlife observation" },
            new { Name = "Mountain Climbing", Description = "Mountain climbing and mountaineering" },
            new { Name = "Water Sports", Description = "Water sports and aquatic activities" },
            new { Name = "Winter Sports", Description = "Winter sports and snow activities" },
            new { Name = "Other", Description = "Other outdoor activities" }
        };

        foreach (var activityTypeData in activityTypes)
        {
            var existingType = await context.ActivityTypes
                .FirstOrDefaultAsync(at => at.Name == activityTypeData.Name);

            if (existingType == null)
            {
                var activityType = new ActivityType
                {
                    Name = activityTypeData.Name,
                    Description = activityTypeData.Description
                };
                context.ActivityTypes.Add(activityType);
                Console.WriteLine($"Activity type created: {activityTypeData.Name}");
            }
        }

        await context.SaveChangesAsync();
    }

    public static async Task SeedTestUsersAndGroup(
        UserManager<AppUser> userManager,
        ApplicationDbContext context,
        RoleManager<Role> roleManager)
    {
        // First, ensure all existing users have User role (if they don't have Admin role)
        var allUsers = userManager.Users.ToList();
        foreach (var existingUser in allUsers)
        {
            var userRoles = await userManager.GetRolesAsync(existingUser);
            // If user has no roles or only has Admin role, ensure they have User role too
            // Actually, admin users should only have Admin role, regular users should have User role
            if (!userRoles.Any() || (!userRoles.Contains("Admin") && !userRoles.Contains("User")))
            {
                // Ensure User role exists
                if (!await roleManager.RoleExistsAsync("User"))
                {
                    var userRole = new Role { Name = "User", RoleID = 1 };
                    userRole.Id = "1";
                    userRole.NormalizedName = "USER";
                    await roleManager.CreateAsync(userRole);
                }
                
                // Add User role to user
                if (!userRoles.Contains("User"))
                {
                    await userManager.AddToRoleAsync(existingUser, "User");
                    Console.WriteLine($"Added User role to existing user: {existingUser.UserName}");
                }
            }
        }

        // Create 3 test users
        var users = new[]
        {
            new { UserName = "alicanaltun", Email = "alicanaltun@routecraft.com", Password = "Alican123!" },
            new { UserName = "özgürevecen", Email = "ozgurevecen@routecraft.com", Password = "Özgür123!" },
            new { UserName = "gürkanaltunok", Email = "gurkanaltunok@routecraft.com", Password = "Gürkan123!" }
        };

        var createdUsers = new List<AppUser>();

        foreach (var userData in users)
        {
            var existingUser = await userManager.FindByEmailAsync(userData.Email);
            if (existingUser == null)
            {
                var user = new AppUser
                {
                    UserName = userData.UserName,
                    Email = userData.Email,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(user, userData.Password);
                if (result.Succeeded)
                {
                    // Ensure User role exists
                    var userRoleExists = await roleManager.RoleExistsAsync("User");
                    if (!userRoleExists)
                    {
                        var userRole = new Role { Name = "User", RoleID = 1 };
                        userRole.Id = "1";
                        userRole.NormalizedName = "USER";
                        await roleManager.CreateAsync(userRole);
                    }
                    
                    // Add user to User role
                    var isInUserRole = await userManager.IsInRoleAsync(user, "User");
                    if (!isInUserRole)
                    {
                        await userManager.AddToRoleAsync(user, "User");
                    }
                    
                    Console.WriteLine($"User created: {userData.UserName}");
                    createdUsers.Add(user);
                }
                else
                {
                    Console.WriteLine($"Failed to create user: {userData.UserName}");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"- {error.Description}");
                    }
                }
            }
            else
            {
                Console.WriteLine($"User already exists: {userData.UserName}");
                createdUsers.Add(existingUser);
            }
        }

        // Get or create ActivityType for test group
        var activityType = await context.ActivityTypes.FirstOrDefaultAsync(at => at.Name == "Hiking");
        if (activityType == null)
        {
            activityType = new ActivityType
            {
                Name = "Hiking",
                Description = "Hiking activities"
            };
            context.ActivityTypes.Add(activityType);
            await context.SaveChangesAsync();
        }

        // Create group (only if we have users)
        var existingGroup = await context.Groups
            .FirstOrDefaultAsync(g => g.Name == "crazyhikers");

        if (existingGroup == null && createdUsers.Count > 0)
        {
            // Use first user as creator
            var creatorId = createdUsers[0].Id;
            
            var group = new Group
            {
                Name = "crazyhikers",
                Description = "Crazy mountaineers group",
                IsPublic = true,
                CreatorId = creatorId,
                IsDeleted = false
            };

            context.Groups.Add(group);
            await context.SaveChangesAsync();

            Console.WriteLine($"Group created: {group.Name} (ID: {group.GroupID})");

            // Add users to group
            for (int i = 0; i < createdUsers.Count; i++)
            {
                var user = createdUsers[i];
                var existingUserGroup = await context.UserGroups
                    .FirstOrDefaultAsync(ug => ug.UserID == user.Id && ug.GroupID == group.GroupID);

                if (existingUserGroup == null)
                {
                    var userGroup = new UserGroup
                    {
                        UserID = user.Id,
                        GroupID = group.GroupID
                    };
                    context.UserGroups.Add(userGroup);
                    var role = i == 0 ? " (Admin)" : "";
                    Console.WriteLine($"User added to group: {user.UserName} (ID: {user.Id}){role}");
                }
            }

            await context.SaveChangesAsync();
            Console.WriteLine($"Successfully created test users and group! Group has {createdUsers.Count} members.");

            // Create follow relationships: alicanaltun follows özgürevecen and gürkanaltunok, they follow back
            if (createdUsers.Count >= 3)
            {
                var alican = createdUsers[0]; // alicanaltun
                var ozgur = createdUsers[1];  // özgürevecen
                var gurkan = createdUsers[2]; // gürkanaltunok

                // alicanaltun follows özgürevecen
                var follow1 = await context.UserFollows
                    .FirstOrDefaultAsync(uf => uf.FollowerId == alican.Id && uf.FollowingId == ozgur.Id);
                if (follow1 == null)
                {
                    context.UserFollows.Add(new UserFollow
                    {
                        FollowerId = alican.Id,
                        FollowingId = ozgur.Id,
                        FollowedAt = DateTime.UtcNow
                    });
                    Console.WriteLine($"Follow relationship created: {alican.UserName} -> {ozgur.UserName}");
                }

                // alicanaltun follows gürkanaltunok
                var follow2 = await context.UserFollows
                    .FirstOrDefaultAsync(uf => uf.FollowerId == alican.Id && uf.FollowingId == gurkan.Id);
                if (follow2 == null)
                {
                    context.UserFollows.Add(new UserFollow
                    {
                        FollowerId = alican.Id,
                        FollowingId = gurkan.Id,
                        FollowedAt = DateTime.UtcNow
                    });
                    Console.WriteLine($"Follow relationship created: {alican.UserName} -> {gurkan.UserName}");
                }

                // özgürevecen follows alicanaltun (back)
                var follow3 = await context.UserFollows
                    .FirstOrDefaultAsync(uf => uf.FollowerId == ozgur.Id && uf.FollowingId == alican.Id);
                if (follow3 == null)
                {
                    context.UserFollows.Add(new UserFollow
                    {
                        FollowerId = ozgur.Id,
                        FollowingId = alican.Id,
                        FollowedAt = DateTime.UtcNow
                    });
                    Console.WriteLine($"Follow relationship created: {ozgur.UserName} -> {alican.UserName}");
                }

                // gürkanaltunok follows alicanaltun (back)
                var follow4 = await context.UserFollows
                    .FirstOrDefaultAsync(uf => uf.FollowerId == gurkan.Id && uf.FollowingId == alican.Id);
                if (follow4 == null)
                {
                    context.UserFollows.Add(new UserFollow
                    {
                        FollowerId = gurkan.Id,
                        FollowingId = alican.Id,
                        FollowedAt = DateTime.UtcNow
                    });
                    Console.WriteLine($"Follow relationship created: {gurkan.UserName} -> {alican.UserName}");
                }

                await context.SaveChangesAsync();
                Console.WriteLine("Follow relationships created successfully!");

                // Create group chat for the group
                var existingGroupChat = await context.GroupChats
                    .FirstOrDefaultAsync(gc => gc.GroupID == group.GroupID && !gc.IsDeleted);
                
                if (existingGroupChat == null)
                {
                    var groupChat = new GroupChat
                    {
                        GroupID = group.GroupID,
                        Name = "General",
                        Description = "General group chat",
                        CreatedAt = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    context.GroupChats.Add(groupChat);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"Group chat created for group: {group.Name} (ID: {groupChat.GroupChatID})");

                    // Add all group members as participants
                    foreach (var user in createdUsers)
                    {
                        var participant = new GroupChatParticipant
                        {
                            GroupChatID = groupChat.GroupChatID,
                            UserId = user.Id,
                            JoinedAt = DateTime.UtcNow,
                            HasLeft = false
                        };
                        context.GroupChatParticipants.Add(participant);
                        Console.WriteLine($"User added to group chat: {user.UserName}");
                    }
                    await context.SaveChangesAsync();
                    Console.WriteLine("All users added to group chat!");

                    // Add example message to group chat
                    var groupChatMessage = new ChatMessage
                    {
                        Content = "Hello hikers",
                        SenderId = alican.Id,
                        GroupChatId = groupChat.GroupChatID,
                        SentAt = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    };
                    context.ChatMessages.Add(groupChatMessage);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Example message added to group chat: 'Hello hikers'");
                }
                else
                {
                    Console.WriteLine($"Group chat already exists for group: {existingGroup.Name}");
                    
                    // Ensure all users are participants
                    foreach (var user in createdUsers)
                    {
                        var existingParticipant = await context.GroupChatParticipants
                            .FirstOrDefaultAsync(p => p.GroupChatID == existingGroupChat.GroupChatID && 
                                                      p.UserId == user.Id);
                        if (existingParticipant == null)
                        {
                            var participant = new GroupChatParticipant
                            {
                                GroupChatID = existingGroupChat.GroupChatID,
                                UserId = user.Id,
                                JoinedAt = DateTime.UtcNow,
                                HasLeft = false
                            };
                            context.GroupChatParticipants.Add(participant);
                            Console.WriteLine($"User added to existing group chat: {user.UserName}");
                        }
                    }
                    await context.SaveChangesAsync();

                    // Add example message if it doesn't exist
                    var existingMessage = await context.ChatMessages
                        .FirstOrDefaultAsync(m => m.GroupChatId == existingGroupChat.GroupChatID && 
                                                  m.Content == "Hello hikers" && 
                                                  !m.IsDeleted);
                    if (existingMessage == null)
                    {
                        var groupChatMessage = new ChatMessage
                        {
                            Content = "Hello hikers",
                            SenderId = alican.Id,
                            GroupChatId = existingGroupChat.GroupChatID,
                            SentAt = DateTime.UtcNow,
                            IsRead = false,
                            IsDeleted = false
                        };
                        context.ChatMessages.Add(groupChatMessage);
                        await context.SaveChangesAsync();
                        Console.WriteLine("Example message added to existing group chat: 'Hello hikers'");
                    }
                }

                // Create private chats between alicanaltun and other users
                // alicanaltun <-> özgürevecen
                var privateChat1 = await context.PrivateChats
                    .FirstOrDefaultAsync(pc => 
                        ((pc.User1Id == alican.Id && pc.User2Id == ozgur.Id) ||
                         (pc.User1Id == ozgur.Id && pc.User2Id == alican.Id)) && 
                        !pc.IsDeleted);
                
                if (privateChat1 == null)
                {
                    privateChat1 = new PrivateChat
                    {
                        User1Id = alican.Id,
                        User2Id = ozgur.Id,
                        CreatedAt = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    context.PrivateChats.Add(privateChat1);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"Private chat created: {alican.UserName} <-> {ozgur.UserName}");

                    // Add example message
                    var privateMessage1 = new ChatMessage
                    {
                        Content = "Hello",
                        SenderId = alican.Id,
                        PrivateChatId = privateChat1.PrivateChatID,
                        SentAt = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    };
                    context.ChatMessages.Add(privateMessage1);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"Example message added to private chat: 'Hello'");
                }
                else
                {
                    // Add example message if it doesn't exist
                    var existingPrivateMessage1 = await context.ChatMessages
                        .FirstOrDefaultAsync(m => m.PrivateChatId == privateChat1.PrivateChatID && 
                                                  m.Content == "Hello" && 
                                                  !m.IsDeleted);
                    if (existingPrivateMessage1 == null)
                    {
                        var privateMessage1 = new ChatMessage
                        {
                            Content = "Hello",
                            SenderId = alican.Id,
                            PrivateChatId = privateChat1.PrivateChatID,
                            SentAt = DateTime.UtcNow,
                            IsRead = false,
                            IsDeleted = false
                        };
                        context.ChatMessages.Add(privateMessage1);
                        await context.SaveChangesAsync();
                        Console.WriteLine($"Example message added to existing private chat: 'Hello'");
                    }
                }

                // alicanaltun <-> gürkanaltunok
                var privateChat2 = await context.PrivateChats
                    .FirstOrDefaultAsync(pc => 
                        ((pc.User1Id == alican.Id && pc.User2Id == gurkan.Id) ||
                         (pc.User1Id == gurkan.Id && pc.User2Id == alican.Id)) && 
                        !pc.IsDeleted);
                
                if (privateChat2 == null)
                {
                    privateChat2 = new PrivateChat
                    {
                        User1Id = alican.Id,
                        User2Id = gurkan.Id,
                        CreatedAt = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    context.PrivateChats.Add(privateChat2);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"Private chat created: {alican.UserName} <-> {gurkan.UserName}");

                    // Add example message
                    var privateMessage2 = new ChatMessage
                    {
                        Content = "Hello",
                        SenderId = alican.Id,
                        PrivateChatId = privateChat2.PrivateChatID,
                        SentAt = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    };
                    context.ChatMessages.Add(privateMessage2);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"Example message added to private chat: 'Hello'");
                }
                else
                {
                    // Add example message if it doesn't exist
                    var existingPrivateMessage2 = await context.ChatMessages
                        .FirstOrDefaultAsync(m => m.PrivateChatId == privateChat2.PrivateChatID && 
                                                  m.Content == "Hello" && 
                                                  !m.IsDeleted);
                    if (existingPrivateMessage2 == null)
                    {
                        var privateMessage2 = new ChatMessage
                        {
                            Content = "Hello",
                            SenderId = alican.Id,
                            PrivateChatId = privateChat2.PrivateChatID,
                            SentAt = DateTime.UtcNow,
                            IsRead = false,
                            IsDeleted = false
                        };
                        context.ChatMessages.Add(privateMessage2);
                        await context.SaveChangesAsync();
                        Console.WriteLine($"Example message added to existing private chat: 'Hello'");
                    }
                }
            }
        }
        else
        {
            Console.WriteLine($"Group already exists: {existingGroup.Name} (ID: {existingGroup.GroupID})");
            
            // Ensure all users are in the group (first user is admin)
            for (int i = 0; i < createdUsers.Count; i++)
            {
                var user = createdUsers[i];
                var existingUserGroup = await context.UserGroups
                    .FirstOrDefaultAsync(ug => ug.UserID == user.Id && ug.GroupID == existingGroup.GroupID);

                if (existingUserGroup == null)
                {
                    var userGroup = new UserGroup
                    {
                        UserID = user.Id,
                        GroupID = existingGroup.GroupID
                    };
                    context.UserGroups.Add(userGroup);
                    var role = i == 0 ? " (Admin)" : "";
                    Console.WriteLine($"User added to existing group: {user.UserName}{role}");
                }
            }
            await context.SaveChangesAsync();

            // Create follow relationships if they don't exist
            if (createdUsers.Count >= 3)
            {
                var alican = createdUsers[0];
                var ozgur = createdUsers[1];
                var gurkan = createdUsers[2];

                var follows = new[]
                {
                    new { Follower = alican, Following = ozgur },
                    new { Follower = alican, Following = gurkan },
                    new { Follower = ozgur, Following = alican },
                    new { Follower = gurkan, Following = alican }
                };

                foreach (var follow in follows)
                {
                    var existing = await context.UserFollows
                        .FirstOrDefaultAsync(uf => uf.FollowerId == follow.Follower.Id && 
                                                   uf.FollowingId == follow.Following.Id);
                    if (existing == null)
                    {
                        context.UserFollows.Add(new UserFollow
                        {
                            FollowerId = follow.Follower.Id,
                            FollowingId = follow.Following.Id,
                            FollowedAt = DateTime.UtcNow
                        });
                        Console.WriteLine($"Follow relationship created: {follow.Follower.UserName} -> {follow.Following.UserName}");
                    }
                }
                await context.SaveChangesAsync();
            }

            // Create or ensure group chat exists
            var groupChat = await context.GroupChats
                .FirstOrDefaultAsync(gc => gc.GroupID == existingGroup.GroupID && !gc.IsDeleted);
            
            if (groupChat == null)
            {
                groupChat = new GroupChat
                {
                    GroupID = existingGroup.GroupID,
                    Name = "General",
                    Description = "General group chat",
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };
                context.GroupChats.Add(groupChat);
                await context.SaveChangesAsync();
                Console.WriteLine($"Group chat created for existing group: {existingGroup.Name}");
            }

            // Ensure all users are participants
            foreach (var user in createdUsers)
            {
                var existingParticipant = await context.GroupChatParticipants
                    .FirstOrDefaultAsync(p => p.GroupChatID == groupChat.GroupChatID && 
                                              p.UserId == user.Id);
                if (existingParticipant == null)
                {
                    var participant = new GroupChatParticipant
                    {
                        GroupChatID = groupChat.GroupChatID,
                        UserId = user.Id,
                        JoinedAt = DateTime.UtcNow,
                        HasLeft = false
                    };
                    context.GroupChatParticipants.Add(participant);
                    Console.WriteLine($"User added to group chat: {user.UserName}");
                }
            }
            await context.SaveChangesAsync();
        }
    }
}

