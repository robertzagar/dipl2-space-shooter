using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dipl2
{
    public static class Scene
    {
        public static List<Entity> listOfEntities = new List<Entity>();
        public static List<Entity> removeList;
        public static List<Entity> addList;
        public static List<GameScreen> screens = new List<GameScreen>();

        public static void AddEntity(Entity newEntity)
        {
            //newEntity.Collision += CollisionHandler.HandleCollision;
            newEntity.Collision += newEntity.HandleCollision;
            listOfEntities.Add(newEntity);
        }

        public static void RemoveEntity(Entity oldEntity)
        {
            //oldEntity.Collision -= CollisionHandler.HandleCollision;
            oldEntity.Collision -= oldEntity.HandleCollision;
            listOfEntities.Remove(oldEntity);
        }

        public static void PrepareForChanges()
        {
            removeList = new List<Entity>();
            addList = new List<Entity>();
        }
        public static void ApplyChanges()
        {
            if (removeList != null)
            {
                foreach (Entity entity in removeList)
                    RemoveEntity(entity);
            }
            if (addList != null)
            {
                foreach (Entity entity in addList)
                    AddEntity(entity);
            }
        }

        public static void Clean()
        {
            listOfEntities = new List<Entity>();
            addList = new List<Entity>();
            removeList = new List<Entity>();
        }

        public static Boolean isEmpty()
        {
            if (listOfEntities.Count == 1)
                return true;
            return false;
        }
    }
}
