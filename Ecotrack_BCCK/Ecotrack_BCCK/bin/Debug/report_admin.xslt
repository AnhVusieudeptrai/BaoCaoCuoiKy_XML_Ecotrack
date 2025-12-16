<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" indent="yes"/>

	<xsl:template match="/DocumentElement">
		<html lang="vi">
			<head>
				<meta charset="UTF-8"/>
				<title>EcoTrack Dashboard - Báo cáo</title>
				<style>
					body {
					font-family: Arial, sans-serif;
					margin: 0;
					padding: 10px 20px;
					background: #f4f7f5;
					color: #222;
					}
					h1 { font-size: 20px; text-align: left; margin: 0 0 10px 0; color: #00a86b; }
					p.small-muted { margin: 2px 0 10px 0; }

					/* KPI table */
					.kpi-table {
					width: 50%;
					margin: 0 0 15px 0;
					border-collapse: collapse;
					}
					.kpi-table td {
					border: none;
					padding: 4px 8px;
					}

					/* History table */
					table {
					width: 100%;
					border-collapse: collapse;
					margin: 0 0 15px 0;
					}
					th {
					background-color: #00a86b;
					color: white;
					padding: 6px 10px;
					text-align: left;
					}
					td {
					padding: 4px 10px;
					border: 1px solid #ccc;
					}
					tr:nth-child(even) td { background-color: #fbfbfb; }
				</style>
			</head>
			<body>

				<h1>🌿 EcoTrack - Báo cáo Admin</h1>
				<p class="small-muted">Dữ liệu từ file thongke.xml</p>

				<!-- KPIs -->
				<table class="kpi-table">
					<tr>
						<td>
							<b>Tổng người dùng:</b>
						</td>
						<td>
							<xsl:value-of select="count(ThongKeList)"/>
						</td>
					</tr>
					<tr>
						<td>
							<b>Tổng điểm:</b>
						</td>
						<td>
							<xsl:value-of select="sum(ThongKeList/TongDiem)"/>
						</td>
					</tr>
				</table>

				<!-- History Table -->
				<table>
					<thead>
						<tr>
							<th>Mã người dùng</th>
							<th>Tên người dùng</th>
							<th>Tổng điểm</th>
							<th>Số hoạt động</th>
						</tr>
					</thead>
					<tbody>
						<xsl:for-each select="ThongKeList">
							<tr>
								<td>
									<xsl:value-of select="MaNguoiDung"/>
								</td>
								<td>
									<xsl:value-of select="HoTen"/>
								</td>
								<td>
									<xsl:value-of select="TongDiem"/>
								</td>
								<td>
									<xsl:value-of select="SoHoatDong"/>
								</td>
							</tr>
						</xsl:for-each>
					</tbody>
				</table>

				<p class="small-muted">
					Ghi chú: File <code>thongke.xml</code> phải nằm cùng thư mục với file này.
				</p>

			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>
