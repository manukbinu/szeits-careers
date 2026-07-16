import { NotificationType } from '../../core/models/enums';

export interface Notification {
  id: number;
  type: NotificationType;
  title: string;
  message: string;
  linkUrl: string | null;
  isRead: boolean;
  createdAt: string;
}
