/** Statistics for one node type. */
export interface NodeTypeCount {
  /** Node type name. */
  type: string
  /** Number of nodes. */
  count: number
  /** Average slot count. */
  avgSlots: number | null
  /** True for the slot type. */
  isSlot: boolean | null
}
