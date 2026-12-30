export interface AuditLogEntry {
  id: number;
  userId: number;
  userName: string;
  action: string;
  entityName: string;
  entityId: number;
  details: string | null;
  timestamp: string;
}

export interface AuditLogQuery {
  userId?: number;
  action?: string;
  from?: string;
  to?: string;
  pageNumber: number;
  pageSize: number;
}