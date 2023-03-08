using System.Linq;
using UnityEngine;
using System;



namespace Edgar.Unity.Examples.CurrentRoomDetection
{
    public class Spawn : DungeonGeneratorPostProcessingGrid2D
    {
        public override void Run(DungeonGeneratorLevelGrid2D level)
        {
            /// <summary>
            /// Move the player to the spawn point of the level.
            /// </summary>
            /// <param name="level"></param>
            private void SetSpawnPosition(DungeonGeneratorLevelGrid2D level)
            {
                // Find the room with the Entrance type
                var entranceRoomInstance = level
                    .RoomInstances
                    .FirstOrDefault(x => (MetroidvaniaRoomType) x.Room).Type == MetroidvaniaRoomType.Entrance);

                if (entranceRoomInstance == null)
                {
                    throw new InvalidOperationException("Could not find Entrance room");
                }

                var roomTemplateInstance = entranceRoomInstance.RoomTemplateInstance;

                // Find the spawn position marker
                var spawnPosition = roomTemplateInstance.transform.Find("SpawnPosition");

                // Move the player to the spawn position
                var player = GameObject.FindWithTag("Player");
                player.transform.position = spawnPosition.position;
            }
        }
    }
}
