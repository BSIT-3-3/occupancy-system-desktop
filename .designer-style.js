const fs = require('fs');

const modules = [
  { designer: 'Forms/UcRoom.Designer.cs', code: 'Forms/UcRoom.cs', grid: 'kdgvRooms', buttons: { btnAdd:'primary',btnEdit:'primary',btnDelete:'danger',btnSave:'primary',btnCancel:'secondary' } },
  { designer: 'Forms/uccDeviceManagement.Designer.cs', code: 'Forms/uccDeviceManagement.cs', grid: 'dgvDevices', buttons: { btnAdd:'primary',btnEdit:'primary',btnDelete:'danger',btnSave:'primary',btnCancel:'secondary' } },
  { designer: 'Forms/ucUserProfile.Designer.cs', code: 'Forms/ucUserProfile.cs', grid: 'dgvUserManagement', buttons: { btnAdd:'primary',btnEdit:'primary',btnDelete:'danger',btnSave:'primary',btnCancel:'secondary' } },
  { designer: 'Forms/ucDeviceMonitoring.Designer.cs', code: 'Forms/ucDeviceMonitoring.cs', grid: 'dgvDeviceMonitoring', buttons: { btnViewHistory:'secondary',btnViewDetails:'primary' } },
  { designer: 'Forms/frmRoomManagementDetails.Designer.cs', code: 'Forms/frmRoomManagementDetails.cs', buttons: { btnEditRoom:'primary' } }
];

const color = rgb => `System.Drawing.Color.FromArgb(${rgb.join(', ')})`;
const colors = {
  primary: { back:[45,96,126], fore:[255,255,255], border:[45,96,126], hover:[37,79,104], down:[29,63,83], size:0 },
  danger: { back:[164,63,70], fore:[255,255,255], border:[164,63,70], hover:[143,49,57], down:[119,40,47], size:0 },
  secondary: { back:[240,244,247], fore:[43,58,71], border:[190,202,212], hover:[225,233,239], down:[210,222,231], size:1 }
};
function buttonLines(name, type) {
  const c=colors[type], q=`this.${name}`;
  return [
    `${q}.BackColor = ${color(c.back)};`,
    `${q}.ForeColor = ${color(c.fore)};`,
    `${q}.FlatStyle = System.Windows.Forms.FlatStyle.Flat;`,
    `${q}.FlatAppearance.BorderSize = ${c.size};`,
    `${q}.FlatAppearance.BorderColor = ${color(c.border)};`,
    `${q}.FlatAppearance.MouseOverBackColor = ${color(c.hover)};`,
    `${q}.FlatAppearance.MouseDownBackColor = ${color(c.down)};`,
    `${q}.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);`,
    `${q}.Cursor = System.Windows.Forms.Cursors.Hand;`,
    `${q}.UseVisualStyleBackColor = false;`
  ];
}
function gridLines(name) {
  const q=`this.${name}`;
  return [
    `${q}.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;`,
    `${q}.AllowUserToAddRows = false;`,
    `${q}.AllowUserToDeleteRows = false;`,
    `${q}.AllowUserToResizeRows = false;`,
    `${q}.AllowUserToOrderColumns = false;`,
    `${q}.ReadOnly = true;`,
    `${q}.MultiSelect = false;`,
    `${q}.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;`,
    `${q}.RowHeadersVisible = false;`,
    `${q}.EnableHeadersVisualStyles = false;`,
    `${q}.BackgroundColor = System.Drawing.Color.White;`,
    `${q}.BorderStyle = System.Windows.Forms.BorderStyle.None;`,
    `${q}.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;`,
    `${q}.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;`,
    `${q}.GridColor = ${color([220,228,234])};`,
    `${q}.ColumnHeadersHeight = 40;`,
    `${q}.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;`,
    `${q}.RowTemplate.Height = 38;`,
    `${q}.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);`,
    `${q}.DefaultCellStyle.ForeColor = ${color([38,50,61])};`,
    `${q}.DefaultCellStyle.BackColor = System.Drawing.Color.White;`,
    `${q}.DefaultCellStyle.SelectionBackColor = ${color([216,233,244])};`,
    `${q}.DefaultCellStyle.SelectionForeColor = ${color([38,50,61])};`,
    `${q}.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);`,
    `${q}.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;`,
    `${q}.RowsDefaultCellStyle.ForeColor = ${color([38,50,61])};`,
    `${q}.RowsDefaultCellStyle.SelectionBackColor = ${color([216,233,244])};`,
    `${q}.RowsDefaultCellStyle.SelectionForeColor = ${color([38,50,61])};`,
    `${q}.AlternatingRowsDefaultCellStyle.BackColor = ${color([245,248,250])};`,
    `${q}.AlternatingRowsDefaultCellStyle.ForeColor = ${color([38,50,61])};`,
    `${q}.AlternatingRowsDefaultCellStyle.SelectionBackColor = ${color([216,233,244])};`,
    `${q}.AlternatingRowsDefaultCellStyle.SelectionForeColor = ${color([38,50,61])};`,
    `${q}.ColumnHeadersDefaultCellStyle.BackColor = ${color([39,60,78])};`,
    `${q}.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;`,
    `${q}.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);`,
    `${q}.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;`,
    `${q}.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);`,
    `${q}.StateCommon.Background.Color1 = System.Drawing.Color.White;`,
    `${q}.StateCommon.Background.Color2 = System.Drawing.Color.White;`,
    `${q}.StateCommon.HeaderColumn.Back.Color1 = ${color([39,60,78])};`,
    `${q}.StateCommon.HeaderColumn.Back.Color2 = ${color([39,60,78])};`,
    `${q}.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White;`,
    `${q}.StateCommon.HeaderColumn.Content.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);`,
    `${q}.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Segoe UI", 9F);`,
    `${q}.StateCommon.DataCell.Content.Color1 = ${color([38,50,61])};`,
    `${q}.StateSelected.DataCell.Back.Color1 = ${color([216,233,244])};`,
    `${q}.StateSelected.DataCell.Back.Color2 = ${color([216,233,244])};`
  ];
}
for(const module of modules) {
  let designer=fs.readFileSync(module.designer,'utf8');
  if(designer.includes('// Shared editable styles')) throw new Error('Styles already inserted: '+module.designer);
  const root=designer.lastIndexOf('            this.AutoScaleDimensions = ');
  if(root<0) throw new Error('Root settings not found: '+module.designer);
  let statements=[];
  if(module.grid) statements.push(...gridLines(module.grid));
  for(const [name,type] of Object.entries(module.buttons)) statements.push(...buttonLines(name,type));
  if(module.designer.includes('ucUserProfile')) statements.push('this.dgvUserManagement.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;');
  const block='            // Shared editable styles\r\n'+statements.map(s=>'            '+s).join('\r\n')+'\r\n';
  designer=designer.slice(0,root)+block+designer.slice(root);
  fs.writeFileSync(module.designer,designer);
  let code=fs.readFileSync(module.code,'utf8');
  code=code.replace(/^\s*AppDataGridViewStyle\.Apply\([^\r\n]+\);\r?\n/gm,'\n');
  code=code.replace(/^\s*AppButtonStyle\.Apply\([^\r\n]+\);\r?\n/gm,'\n');
  if(module.designer.includes('ucUserProfile')) code=code.replace(/^\s*dgvUserManagement\.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode\.DisplayedCells;\r?\n/m,'\n');
  fs.writeFileSync(module.code,code);
}
