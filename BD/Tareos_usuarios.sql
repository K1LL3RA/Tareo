--select * from Usuario
--select * from Menu
--select * from Usuario_Menu

-->oca$2022: b2NhJDIwMjI=

-->usuarios
insert into Usuario(Usuario, Contrasena, Nombres)
values	('fernando.cipriani','b2NhJDIwMjI=','Fernando Cipriani'),
		('romina.melo','b2NhJDIwMjI=','Romina Melo'),
		('greta.castillo','b2NhJDIwMjI=','Greta Castillo'),
		('jordan.meza','b2NhJDIwMjI=','Jordan Meza'),
		('milagros.guerra','b2NhJDIwMjI=','Milagros Guerra'),
		('billston.apaza','b2NhJDIwMjI=','Billston Apaza')

-->opciones de menu por usuario
insert into Usuario_Menu (Usuario, Cod_Menu)
select 'billston.apaza',Cod_Menu from Usuario_Menu where Usuario = 'marcos.luna'

insert into Usuario_Menu (Usuario, Cod_Menu)
values	('fernando.cipriani',1),
		('fernando.cipriani',2),
		('fernando.cipriani',6),
		('fernando.cipriani',8),
		('fernando.cipriani',10)

insert into Usuario_Menu (Usuario, Cod_Menu)
values	('romina.melo',1),
		('romina.melo',5),
		('romina.melo',8),
		('romina.melo',10)

insert into Usuario_Menu (Usuario, Cod_Menu)
values	('greta.castillo',1),
		('greta.castillo',5),
		('greta.castillo',8),
		('greta.castillo',10)

insert into Usuario_Menu (Usuario, Cod_Menu)
values	('jordan.meza',1),
		('jordan.meza',7),
		('jordan.meza',17),
		('jordan.meza',9),
		('jordan.meza',13),
		('jordan.meza',8),
		('jordan.meza',10),
		('jordan.meza',12)

insert into Usuario_Menu (Usuario, Cod_Menu)
values	('milagros.guerra',1),
		('milagros.guerra',7),
		('milagros.guerra',17),
		('milagros.guerra',13),
		('milagros.guerra',8),
		('milagros.guerra',10)